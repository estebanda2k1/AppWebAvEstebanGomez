using System;
using System.Configuration;
using System.Data;
using System.Text;
using System.Web;

namespace WebAppPoliMusicV3
{
    public partial class WebForm1 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                LoadUser();
                LoadSongs();
            }
        }

        private void LoadUser()
        {
            EntityLayer.PoliMusicV3.User user =
                Session[EntityLayer.PoliMusicV3.Util.Constants.USER] as EntityLayer.PoliMusicV3.User;
            string userName = user == null || string.IsNullOrEmpty(user.UserName) ? "amigo" : user.UserName;
            litUserName.Text = HttpUtility.HtmlEncode(userName);
        }

        private void LoadSongs()
        {
            string connectionString =
                ConfigurationManager.ConnectionStrings["BDD_PoliMusicConnectionString"].ConnectionString;
            DataTable songs = new BLL.PoliMusicV3.Song(connectionString).Read();
            litSongCount.Text = songs.Rows.Count.ToString();

            if (songs.Rows.Count == 0)
            {
                litSongs.Text = "<p class=\"song-empty\">Aún no hay canciones disponibles.</p>";
                return;
            }

            StringBuilder markup = new StringBuilder();
            int position = 1;
            foreach (DataRow row in songs.Rows)
            {
                string songName = Convert.ToString(row["SONG_NAME"]);
                string songPath = Convert.ToString(row["SONG_PATH"]);
                string safeTitle = HttpUtility.HtmlEncode(songName);
                string safeSearchTitle = HttpUtility.HtmlAttributeEncode(songName.ToLowerInvariant());
                string safePath = HttpUtility.HtmlAttributeEncode(ResolveUrl(songPath));
                string plays = HttpUtility.HtmlEncode(Convert.ToString(row["PLAYS"]));

                markup.Append("<article class=\"song-card\" data-title=\"");
                markup.Append(safeSearchTitle);
                markup.Append("\"><span class=\"song-index\">");
                markup.Append(position++);
                markup.Append("</span><img class=\"song-cover\" src=\"");
                markup.Append(ResolveUrl("~/PlaylistImages/default.jpg"));
                markup.Append("\" alt=\"\" /><div><p class=\"song-title\">");
                markup.Append(safeTitle);
                markup.Append("</p><span class=\"song-meta\">PoliMusic library</span></div>");
                markup.Append("<audio class=\"song-audio\" controls preload=\"none\" src=\"");
                markup.Append(safePath);
                markup.Append("\">Tu navegador no admite audio HTML5.</audio>");
                markup.Append("<div class=\"song-plays\"><strong>");
                markup.Append(plays);
                markup.Append("</strong>reproducciones</div></article>");
            }
            litSongs.Text = markup.ToString();
        }
    }
}