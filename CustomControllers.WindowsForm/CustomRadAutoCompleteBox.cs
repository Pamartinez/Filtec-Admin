using System.ComponentModel;
using Telerik.WinControls.UI;

namespace CustomControllers.WindowsForm
{
    public class CustomRadAutoCompleteBox : RadAutoCompleteBox
    {
        private SuggestMode _suggestMode =SuggestMode.Contains;

        private readonly StringComparison _stringComparison = StringComparison.InvariantCultureIgnoreCase;

        public CustomRadAutoCompleteBox()
        {
            this.Multiline = true;
            this.ShowClearButton = true;
            this.ThemeName = "Fluent";
            this.ListElement.Filter = DefaultFilter; 
            AutoCompleteDisplayMember = "Name";
            AutoCompleteValueMember = "Id";

            DropDownMinSize = DropDownMinSize with { Height = 200 };

        }

        private bool DefaultFilter(RadListDataItem item)
        {
            switch (_suggestMode)
            {
                case SuggestMode.StartWiths:
                    return (item.Text ?? string.Empty).StartsWith(ListElement.PatternText ?? string.Empty, this._stringComparison);
                case SuggestMode.Contains:
                    return (item.Text ?? string.Empty).IndexOf(ListElement.PatternText ?? string.Empty, this._stringComparison) >= 0;
                default:
                    return (item.Text ?? string.Empty).StartsWith(ListElement.PatternText ?? string.Empty, this._stringComparison);
            }
        }

        [DefaultValue(SuggestMode.Contains)]
        public SuggestMode AutoCompleteSuggestMode
        {
            get => _suggestMode;
            set => _suggestMode = value;
        }

        private bool _autoCompleteOnly;

        public bool AutoCompleteOnly
        {
            get => _autoCompleteOnly;
            set => _autoCompleteOnly = value;
        }


        private char _previews = (char)Keys.Enter;

        protected override void OnKeyPress(KeyPressEventArgs e)
        {
            if (!AutoCompleteOnly)
            {
                if (_previews != (char)Keys.Enter && _previews != (char)Keys.Space)
                {
                    if (e.KeyChar == (char)Keys.Enter || e.KeyChar == (char)Keys.Space)
                    {
                        if (!this.Text.Trim().EndsWith(Delimiter.ToString()))
                        {
                            this.Text += Delimiter;
                            this.TextBoxElement.SelectionStart = this.Text.Length;
                        }
                    }
                }
                else
                {
                    e.Handled = false;
                }

                _previews = e.KeyChar;
            }
            else
            {
                e.Handled = e.KeyChar == (char)Keys.Enter || e.KeyChar == (char)Keys.Space || e.KeyChar == Delimiter;
            }

            base.OnKeyPress(e);
        }
    }
}
