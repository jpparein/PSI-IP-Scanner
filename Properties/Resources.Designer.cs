using System.Drawing;
using System.Resources;

namespace PSI_IP_Scanner.Properties
{
    internal static class Resources
    {
        private static ResourceManager? _rm;
        private static ResourceManager RM => _rm ??= new ResourceManager(
            "PSI_IP_Scanner.Properties.Resources", typeof(Resources).Assembly);

        internal static Bitmap? menu_prefs => RM.GetObject("menu_prefs") as Bitmap;
        internal static Bitmap? menu_ports => RM.GetObject("menu_ports") as Bitmap;
        internal static Bitmap? menu_stats => RM.GetObject("menu_stats") as Bitmap;
        internal static Bitmap? menu_subnet => RM.GetObject("menu_subnet") as Bitmap;
        internal static Bitmap? menu_wol => RM.GetObject("menu_wol") as Bitmap;
        internal static Bitmap? menu_favorites => RM.GetObject("menu_favorites") as Bitmap;
        internal static Bitmap? menu_about => RM.GetObject("menu_about") as Bitmap;
        internal static Bitmap? menu_file => RM.GetObject("menu_file") as Bitmap;
        internal static Bitmap? menu_export => RM.GetObject("menu_export") as Bitmap;
        internal static Bitmap? menu_csv => RM.GetObject("menu_csv") as Bitmap;
        internal static Bitmap? menu_txt => RM.GetObject("menu_txt") as Bitmap;
        internal static Bitmap? menu_xml => RM.GetObject("menu_xml") as Bitmap;
        internal static Bitmap? menu_json => RM.GetObject("menu_json") as Bitmap;
        internal static Bitmap? menu_html => RM.GetObject("menu_html") as Bitmap;
        internal static Bitmap? menu_exit => RM.GetObject("menu_exit") as Bitmap;
        internal static Bitmap? menu_scan => RM.GetObject("menu_scan") as Bitmap;
        internal static Bitmap? menu_stop => RM.GetObject("menu_stop") as Bitmap;
        internal static Bitmap? menu_rescan => RM.GetObject("menu_rescan") as Bitmap;
        internal static Bitmap? menu_delete => RM.GetObject("menu_delete") as Bitmap;
        internal static Bitmap? menu_copy => RM.GetObject("menu_copy") as Bitmap;
        internal static Bitmap? menu_history => RM.GetObject("menu_history") as Bitmap;
        internal static Bitmap? menu_tools => RM.GetObject("menu_tools") as Bitmap;
        internal static Bitmap? menu_alive => RM.GetObject("menu_alive") as Bitmap;
        internal static Bitmap? menu_dead => RM.GetObject("menu_dead") as Bitmap;
        internal static Bitmap? menu_filter => RM.GetObject("menu_filter") as Bitmap;
        internal static Bitmap? menu_invert => RM.GetObject("menu_invert") as Bitmap;
        internal static Bitmap? menu_language => RM.GetObject("menu_language") as Bitmap;
        internal static Bitmap? menu_website => RM.GetObject("menu_website") as Bitmap;
        internal static Bitmap? menu_faq => RM.GetObject("menu_faq") as Bitmap;
        internal static Bitmap? menu_bug => RM.GetObject("menu_bug") as Bitmap;
        internal static Bitmap? menu_terminal => RM.GetObject("menu_terminal") as Bitmap;
        internal static Bitmap? menu_browser => RM.GetObject("menu_browser") as Bitmap;
        internal static Bitmap? menu_select_all => RM.GetObject("menu_select_all") as Bitmap;
        internal static Icon? app_icon => RM.GetObject("app_icon") as Icon;
    }
}
