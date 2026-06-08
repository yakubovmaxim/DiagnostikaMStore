using DiagnostikaMStore.Controls;
using DiagnostikaMStore.Models;
using DiagnostikaMStore.Utilities;

namespace DiagnostikaMStore.Forms;

internal sealed class ProfileForm : Form
{
    private readonly CurrentUser _user;

    public ProfileForm(CurrentUser user)
    {
        _user = user;
        Ui.ConfigureForm(this, "Профиль", 580, 640);
        BuildLayout();
    }

    private void BuildLayout()
    {
        var outer = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(24),
            ColumnCount = 1,
            RowCount = 1
        };

        var card = new ProfileCard(_user)
        {
            Dock = DockStyle.Fill
        };
        card.BackRequested += (_, _) => Close();
        card.EditRequested += (_, _) => EditProfile(card);
        card.LogoutRequested += (_, _) =>
        {
            DialogResult = DialogResult.Abort;
            Close();
        };

        outer.Controls.Add(card, 0, 0);
        Controls.Add(outer);
    }

    private void EditProfile(ProfileCard card)
    {
        using var editForm = new ProfileEditForm(_user);
        if (editForm.ShowDialog(this) == DialogResult.OK)
        {
            card.RefreshData();
        }
    }
}
