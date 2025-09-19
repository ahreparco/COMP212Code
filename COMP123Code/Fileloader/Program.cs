using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fileloader
{
    internal class Program
    {
        [Flags]
        public enum SongGenre
        {
            Unclassified = 0,
            Pop = 1,
            Rock = 2,
            Blues = 4,
            Country = 8,
            Metal = 16,
            Soul = 32
        }

        public class Song
        {
            public string Artist { get; }
            public string Title { get; }
            public double Length { get; }
            public SongGenre Genre { get; }

            public Song(string title, string artist, double length, SongGenre genre)
            {
                this.Title = title;
                this.Artist = artist;
                this.Length = length;
                this.Genre = genre;
            }
            public override string ToString()
            {
                return $"{Title} by {Artist} ({Genre}) {Length}min";
            }
        }

        public static class Library
        {
            public static List<Song> songs = new List<Song>();

            public static void DisplaySongs()
            {
                foreach (var song in songs)
                {
                    Console.WriteLine(song);
                }
            }

            public static void DisplaySongs(double longerThan)
            {
                foreach (var song in songs)
                {
                    if (song.Length > longerThan)
                    {
                        Console.WriteLine(song);
                    }
                }
            }

            public static void DisplaySongs(SongGenre genre)
            {
                foreach (var song in songs)
                {
                    if (song.Genre == genre)
                    {
                        Console.WriteLine(song);
                    }
                }
            }

            public static void DisplaySongs(string artist)
            {
                foreach (var song in songs)
                {
                    if (song.Artist == artist)
                    {
                        Console.WriteLine(song);
                    }
                }
            }

            public static void LoadSongs(string fileName)
            {
                string title;
                string artist;
                string length;
                string genre;
                string line;
                using (TextReader reader = new StreamReader(fileName))
                {
                    while ((line = reader.ReadLine()) != null)
                    {
                        title = line.Trim();
                        artist = reader.ReadLine().Trim();
                        length = reader.ReadLine().Trim();
                        genre = reader.ReadLine().Trim();
                        if (Enum.TryParse<SongGenre>(genre, out SongGenre parsedGenre))
                        {
                            Song song = new Song(title, artist, Convert.ToDouble(length), parsedGenre);
                            songs.Add(song);
                        }
                    }
                }
            }
        }
        static void Main(string[] args)
        {
            //To test the constructor and the ToString method
            Console.WriteLine(new Song("Baby", "Justin Bebier", 3.35, SongGenre.Pop));

            //This is first time that you are using the bitwise or. It is used to specify a combination of genres
            Console.WriteLine(new Song("The Promise", "Chris Cornell", 4.26, SongGenre.Country | SongGenre.Rock));

            //Class methods are invoke with the class name
            Library.LoadSongs("Week_03_lab_09_songs4.txt");
            Console.WriteLine("\n\nAll songs");
            Library.DisplaySongs();

            SongGenre genre = SongGenre.Rock;
            Console.WriteLine($"\n\n{genre} songs");
            Library.DisplaySongs(genre);

            string artist = "Bob Dylan";
            Console.WriteLine($"\n\nSongs by {artist}");
            Library.DisplaySongs(artist);

            double length = 5.0;
            Console.WriteLine($"\n\nSongs more than {length}mins");
            Library.DisplaySongs(length);
        }
    }
}
