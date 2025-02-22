namespace CustomControllers.WindowsForm.CustomNumericUpDown
{
   public class CustomNumericUpDown : NumericUpDown
    {
        private int _digitCount = 2;

        /// <summary>
        /// Gets or sets the number of digits to display with leading zeros.
        /// </summary>
        public int DigitCount
        {
            get => _digitCount;
            set
            {
                if (value < 1) throw new ArgumentOutOfRangeException(nameof(DigitCount), "Digit count must be at least 1.");
                _digitCount = value;
                UpdateEditText(); // Update display immediately
            }
        }

        protected override void UpdateEditText()
        {
            this.Text = this.Value.ToString(new string('0', _digitCount));
        }
    }
}
