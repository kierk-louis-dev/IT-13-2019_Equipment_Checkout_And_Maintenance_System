using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace EquipTrack
{
    /// <summary>
    /// Adds "type to filter" suggestions to a TextBox. As the user types, a list of items that
    /// contain every typed word (case-insensitive, anywhere in the text) appears under the box.
    /// </summary>
    internal sealed class TypeaheadBox<T> where T : class
    {
        private const int MaxVisibleRows = 8;

        private readonly TextBox box;
        private readonly ListBox list;
        private readonly Func<IList<T>> source;
        private readonly Func<T, string> display;
        private readonly Func<T, string> searchText;
        private readonly Action<T> chosen;
        private readonly Action leftWithoutChoice;

        private List<T> items = new List<T>();
        private List<T> matches = new List<T>();
        private bool suppress;

        /// <param name="source">Returns the current choices; read each time the box gets focus.</param>
        /// <param name="display">Text shown for a suggestion.</param>
        /// <param name="searchText">Text the typed words are matched against.</param>
        /// <param name="chosen">Called when the user picks a suggestion.</param>
        /// <param name="leftWithoutChoice">Called when focus leaves the box without picking (restore or clear it).</param>
        public TypeaheadBox(TextBox box, Func<IList<T>> source, Func<T, string> display, Func<T, string> searchText,
            Action<T> chosen, Action leftWithoutChoice)
        {
            this.box = box;
            this.source = source;
            this.display = display;
            this.searchText = searchText;
            this.chosen = chosen;
            this.leftWithoutChoice = leftWithoutChoice;

            list = new ListBox
            {
                Visible = false,
                TabStop = false,
                IntegralHeight = false,
                BorderStyle = BorderStyle.FixedSingle,
                Font = box.Font
            };

            box.Enter += (sender, args) => items = (source() ?? new List<T>()).ToList();
            box.TextChanged += (sender, args) =>
            {
                if (!suppress)
                    ShowMatches();
            };
            box.KeyDown += OnKeyDown;
            box.Leave += (sender, args) => CheckFocusLost();
            box.Disposed += (sender, args) => list.Dispose();
            list.Leave += (sender, args) => CheckFocusLost();
            list.MouseDown += (sender, args) =>
            {
                int index = list.IndexFromPoint(args.Location);
                if (index >= 0 && index < matches.Count)
                    Commit(matches[index]);
            };
        }

        /// <summary>Sets the box text without opening the suggestion list.</summary>
        public void SetText(string text)
        {
            suppress = true;
            box.Text = text ?? string.Empty;
            suppress = false;
            Hide();
        }

        private void OnKeyDown(object sender, KeyEventArgs args)
        {
            if (args.KeyCode == Keys.Down || args.KeyCode == Keys.Up)
            {
                if (!list.Visible)
                {
                    if (args.KeyCode == Keys.Down)
                        ShowMatches();
                }
                else if (matches.Count > 0)
                {
                    int next = list.SelectedIndex + (args.KeyCode == Keys.Down ? 1 : -1);
                    list.SelectedIndex = Math.Max(0, Math.Min(matches.Count - 1, next));
                }
                args.Handled = args.SuppressKeyPress = true;
            }
            else if (args.KeyCode == Keys.Enter && list.Visible)
            {
                if (list.SelectedIndex >= 0 && list.SelectedIndex < matches.Count)
                    Commit(matches[list.SelectedIndex]);
                else
                    Hide();
                args.Handled = args.SuppressKeyPress = true;
            }
            else if (args.KeyCode == Keys.Escape && list.Visible)
            {
                Hide();
                args.Handled = args.SuppressKeyPress = true;
            }
        }

        private void ShowMatches()
        {
            string[] words = box.Text.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            matches = items.Where(item =>
            {
                string haystack = searchText(item) ?? string.Empty;
                return words.All(word => haystack.IndexOf(word, StringComparison.OrdinalIgnoreCase) >= 0);
            }).ToList();

            if (!box.Focused || matches.Count == 0)
            {
                Hide();
                return;
            }

            list.BeginUpdate();
            list.Items.Clear();
            foreach (T match in matches)
                list.Items.Add(display(match) ?? string.Empty);
            list.SelectedIndex = 0;
            list.EndUpdate();

            Form form = box.FindForm();
            if (form == null)
                return;
            if (list.Parent != form)
                form.Controls.Add(list);

            list.Width = box.Width;
            list.Height = Math.Min(matches.Count, MaxVisibleRows) * list.ItemHeight + 4;
            list.Location = form.PointToClient(box.Parent.PointToScreen(new Point(box.Left, box.Bottom)));
            list.Visible = true;
            list.BringToFront();
        }

        private void Commit(T item)
        {
            Hide();
            chosen(item);
        }

        private void Hide()
        {
            list.Visible = false;
        }

        private void CheckFocusLost()
        {
            // Focus moves box -> list when a suggestion is clicked, so decide after it has settled.
            if (!box.IsHandleCreated)
                return;
            box.BeginInvoke(new Action(() =>
            {
                if (box.Focused || list.Focused)
                    return;
                Hide();
                leftWithoutChoice();
            }));
        }
    }
}
