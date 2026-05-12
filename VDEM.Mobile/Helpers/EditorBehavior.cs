using System.Text.RegularExpressions;
using Xamarin.Forms;
using System.Linq;

namespace VDEM.Mobile.Helpers
{
    public class EditorBehavior : Behavior<Editor>
    {
        private static readonly Regex AllowedCharactersRegex =
           new Regex(@"^[a-zA-Z0-9\s\-\._@,'""%*\(\)\+=:<>?/\\]+$", RegexOptions.Compiled);
        protected override void OnAttachedTo(Editor editor)
        {
            editor.TextChanged += OnTextChanged;
            base.OnAttachedTo(editor);
        }

        protected override void OnDetachingFrom(Editor editor)
        {
            editor.TextChanged -= OnTextChanged;
            base.OnDetachingFrom(editor);
        }

        private void OnTextChanged(object sender, TextChangedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(e.NewTextValue))
                return;

            // Remove non-alphanumeric characters (emojis, special characters)
            string filteredText = string.Concat(e.NewTextValue.Where(c => AllowedCharactersRegex.IsMatch(c.ToString())));

            if (e.NewTextValue != filteredText)
            {
                ((Editor)sender).Text = filteredText;
            }
        }
    }
}
