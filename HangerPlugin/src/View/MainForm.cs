namespace HangerPlugin.View
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Drawing;
    using System.Globalization;
    using System.Linq;
    using System.Text;
    using System.Windows.Forms;
    using HangerPlugin.Core;
    using HangerPlugin.Wrapper;

    /// <summary>
    /// Главное окно плагина: ввод параметров, их проверка и запуск построения.
    /// </summary>
    public partial class MainForm : Form
    {
        private static readonly NumberFormatInfo _numberFormat =
            new NumberFormatInfo { NumberDecimalSeparator = "," };

        private static readonly Color _errorColor = Color.LightCoral;

        private readonly Parameters _parameters;

        private readonly HangerBuilder _builder;

        /// <summary>
        /// Инициализирует компоненты формы и объекты Parameters и HangerBuilder.
        /// </summary>
        public MainForm()
        {
            InitializeComponent();
            _parameters = new Parameters();
            _builder = new HangerBuilder();
            InitializeFields();
            InitializeOptions();
            SubscribeToLiveValidation();
        }

        private static string Format(double value)
        {
            return value.ToString(_numberFormat);
        }

        private static string CreateBuildError(Exception exception)
        {
            if (exception is InvalidOperationException)
            {
                return exception.Message;
            }

            return "Не удалось построить деталь: " + exception.Message;
        }

        private void InitializeFields()
        {
            BindField(
                centerDistanceTextBox,
                centerDistanceRangeLabel,
                ParameterType.CenterDistance);
            BindField(
                baseThicknessTextBox,
                baseThicknessRangeLabel,
                ParameterType.BaseThickness);
            BindField(
                slotWidthTextBox,
                slotWidthRangeLabel,
                ParameterType.SlotWidth);
            BindField(
                frameHoleDiameterTextBox,
                frameHoleDiameterRangeLabel,
                ParameterType.FrameHoleDiameter);
            BindField(
                hangerLengthTextBox,
                hangerLengthRangeLabel,
                ParameterType.HangerLength);
            BindField(
                derailleurHoleDiameterTextBox,
                derailleurHoleDiameterRangeLabel,
                ParameterType.DerailleurHoleDiameter);
            BindField(
                chamferSizeTextBox,
                chamferSizeRangeLabel,
                ParameterType.ChamferSize);
        }

        private void InitializeOptions()
        {
            foreach (ThreadStandard thread in ThreadStandard.All)
            {
                threadComboBox.Items.Add(thread);
            }

            threadComboBox.SelectedItem = _parameters.Thread;
            UpdateChamferRange();
        }

        private void SubscribeToLiveValidation()
        {
            foreach (TextBox textBox in valuesGroupBox.Controls.OfType<TextBox>())
            {
                textBox.TextChanged += TextBox_TextChanged;
            }

            chamferSizeTextBox.TextChanged += TextBox_TextChanged;
        }

        private void UpdateChamferRange()
        {
            Parameter chamfer = _parameters.GetParameter(ParameterType.ChamferSize);
            chamferSizeRangeLabel.Text =
                $"{Format(chamfer.MinValue)}-{Format(_parameters.MaxChamferSize)} мм";
        }

        private void ThreadCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            _parameters.HasThread = threadCheckBox.Checked;
            threadComboBox.Enabled = threadCheckBox.Checked;
            derailleurHoleDiameterTextBox.Enabled = !threadCheckBox.Checked;
            if (threadCheckBox.Checked)
            {
                SetTextBoxState(derailleurHoleDiameterTextBox, null);
            }
            else
            {
                TryApplyValue(derailleurHoleDiameterTextBox);
            }
        }

        private void ThreadComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            _parameters.Thread = (ThreadStandard)threadComboBox.SelectedItem;
        }

        private void ChamferCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            _parameters.HasChamfers = chamferCheckBox.Checked;
            chamferSizeTextBox.Enabled = chamferCheckBox.Checked;
            if (chamferCheckBox.Checked)
            {
                TryApplyValue(chamferSizeTextBox);
            }
            else
            {
                SetTextBoxState(chamferSizeTextBox, null);
            }
        }

        private void BindField(TextBox textBox, Label rangeLabel, ParameterType type)
        {
            Parameter parameter = _parameters.GetParameter(type);
            textBox.Tag = type;
            textBox.Text = Format(parameter.Value);
            rangeLabel.Text = $"{Format(parameter.MinValue)}-{Format(parameter.MaxValue)} мм";
        }

        private void TextBox_Validating(object sender, CancelEventArgs e)
        {
            TryApplyValue((TextBox)sender);
        }

        private void TextBox_TextChanged(object sender, EventArgs e)
        {
            var textBox = (TextBox)sender;
            TryApplyValue(textBox);
            if (textBox == baseThicknessTextBox && chamferSizeTextBox.Enabled)
            {
                TryApplyValue(chamferSizeTextBox);
            }
        }

        private void BuildButton_Click(object sender, EventArgs e)
        {
            var errors = new List<string>();
            foreach (TextBox textBox in GetParameterTextBoxes())
            {
                string error = TryApplyValue(textBox);
                if (error != null)
                {
                    errors.Add(error);
                }
            }

            if (errors.Count == 0)
            {
                errors.AddRange(_parameters.Validate());
            }

            if (errors.Count > 0)
            {
                ShowErrors(errors);
                return;
            }

            Cursor = Cursors.WaitCursor;
            try
            {
                _builder.Build(_parameters);
            }
            catch (Exception exception)
            {
                ShowErrors(new[] { CreateBuildError(exception) });
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void SetTextBoxState(TextBox textBox, string error)
        {
            textBox.BackColor = error == null ? SystemColors.Window : _errorColor;
            toolTip.SetToolTip(textBox, error ?? string.Empty);
        }

        private void ShowErrors(IReadOnlyList<string> errors)
        {
            var message = new StringBuilder();
            message.AppendLine("Построение невозможно: параметры не удовлетворяют ограничениям.");
            message.AppendLine();
            foreach (string error in errors)
            {
                message.AppendLine("- " + error);
            }

            MessageBox.Show(
                message.ToString(),
                "Ошибка построения",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }

        private IEnumerable<TextBox> GetParameterTextBoxes()
        {
            return valuesGroupBox.Controls
                .OfType<TextBox>()
                .OrderBy(textBox => textBox.TabIndex)
                .Append(chamferSizeTextBox)
                .Where(textBox => textBox.Enabled);
        }

        private string TryApplyValue(TextBox textBox)
        {
            var type = (ParameterType)textBox.Tag;
            Parameter parameter = _parameters.GetParameter(type);
            string input = textBox.Text.Trim().Replace('.', ',');
            string error = null;
            double value;
            const NumberStyles styles =
                NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint;
            if (!double.TryParse(input, styles, _numberFormat, out value))
            {
                error = $"Введите числовое значение параметра «{parameter.Name}».";
            }
            else
            {
                try
                {
                    _parameters.SetValue(type, value);
                    UpdateChamferRange();
                    if (type == ParameterType.ChamferSize
                        && value > _parameters.MaxChamferSize)
                    {
                        error = "Катет фаски C не должен превышать "
                            + $"{Format(_parameters.MaxChamferSize)} мм при текущей "
                            + "толщине основания P4.";
                    }
                }
                catch (ArgumentOutOfRangeException)
                {
                    error = $"Значение параметра «{parameter.Name}» должно быть "
                        + $"от {Format(parameter.MinValue)} до {Format(parameter.MaxValue)} мм.";
                }
            }

            SetTextBoxState(textBox, error);
            return error;
        }
    }
}
