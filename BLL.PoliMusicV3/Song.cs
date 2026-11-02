using System.Data;

namespace BLL.PoliMusicV3
{
    public class Song
    {
        private readonly string strConnectionString;

        public Song(string strConnString)
        {
            strConnectionString = strConnString;
        }

        public DataTable Read()
        {
            return new DAL.PoliMusicV3.Song(strConnectionString).Read();
        }

        public DataTable GetById(int idSong)
        {
            return new DAL.PoliMusicV3.Song(strConnectionString).GetById(idSong);
        }

        public int Save(string songName, string songPath, int plays)
        {
            return new DAL.PoliMusicV3.Song(strConnectionString).Save(songName, songPath, plays);
        }

        public int Update(int idSong, string songName, string songPath, int plays)
        {
            return new DAL.PoliMusicV3.Song(strConnectionString).Update(idSong, songName, songPath, plays);
        }

        public int Delete(int idSong)
        {
            return new DAL.PoliMusicV3.Song(strConnectionString).Delete(idSong);
        }
    }
}
