using System;
using System.Diagnostics;
using System.Windows.Controls;
using System.Windows.Navigation;

namespace InstallationStatusUpdater.Presentation
{
    public partial class InstallationStatusUpdaterSettingsView : UserControl
    {
        public InstallationStatusUpdaterSettingsView()
        {
            InitializeComponent();
        }

        private void Hyperlink_RequestNavigate(object sender, RequestNavigateEventArgs e)
        {
            if (e.Uri != null && (e.Uri.Scheme == Uri.UriSchemeHttps || e.Uri.Scheme == Uri.UriSchemeHttp))
            {
                Process.Start(new ProcessStartInfo(e.Uri.AbsoluteUri) { UseShellExecute = true });
            }
            e.Handled = true;
        }
    }
}
