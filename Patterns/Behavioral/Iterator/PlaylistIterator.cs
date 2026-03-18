using System.Collections.Generic;

namespace DesignPatternsAPI.Patterns.Behavioral.Iterator
{
    // <summary>
    // Iterator Pattern: Provides a way to access the elements of an aggregate object 
    // sequentially without exposing its underlying representation.
    // 
    // Use Case: A Custom Music Playlist where songs are stored in a complex internal structure 
    // (like a graph, linked list or tree). The client app just wants to hit "Next Track", so 
    // we provide a PlaylistIterator that simply outputs the next song, hiding the complexity.
    //
    // When to Use:
    // 1. Data Structure Independence: When you want to traverse elements without exposing the internal structure (list, stack, tree)
    // 2. Uniform Traversal: When you want to extract traversal behaviors into separate classes, allowing multiple simultaneous traversals.
    // </summary>

    // Our Custom Data Model
    public class Song
    {
        public string Title { get; set; } = string.Empty;
        public string Artist { get; set; } = string.Empty;
    }

    // 1. Iterator Interface
    public interface IIterator<T>
    {
        bool HasNext();
        T GetNext();
    }

    // 2. Iterable Collection Interface
    public interface IPlaylistCollection
    {
        IIterator<Song> CreateIterator();
    }

    // 3. Concrete Collection
    public class MusicPlaylist : IPlaylistCollection
    {
        // Internal representation is an array but could be anything (List, Graph, etc)
        private readonly List<Song> _songs = new List<Song>();

        public void AddSong(Song song) => _songs.Add(song);

        public int Count => _songs.Count;
        public Song GetSongAt(int index) => _songs[index];

        public IIterator<Song> CreateIterator()
        {
            return new PlaylistIterator(this);
        }
    }

    // 4. Concrete Iterator
    public class PlaylistIterator : IIterator<Song>
    {
        private readonly MusicPlaylist _playlist;
        private int _currentIndex = 0;

        public PlaylistIterator(MusicPlaylist playlist)
        {
            _playlist = playlist;
        }

        public bool HasNext()
        {
            return _currentIndex < _playlist.Count;
        }

        public Song GetNext()
        {
            if (HasNext())
            {
                Song song = _playlist.GetSongAt(_currentIndex);
                _currentIndex++;
                return song;
            }
            return null;
        }
    }
}
