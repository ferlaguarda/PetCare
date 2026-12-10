namespace PetCare.WinForms;

internal static class UiMessages
{
    public static void ShowError(IWin32Window owner, Exception exception)
    {
        MessageBox.Show(owner, exception.Message, "PetCare", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}