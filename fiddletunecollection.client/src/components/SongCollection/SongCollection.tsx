import { useState } from 'react';
import SongCard, { type Song } from '../SongCard/SongCard';
import styles from './SongCollection.module.css';

interface SongCollectionProps {
    headingLevel: 1 | 2 | 3 | 4 | 5 | 6;
    songs: Song[];
}

function SongCollection({ headingLevel, songs }: SongCollectionProps) {
  // This should probably be the ID/SongGUID of the song playing. 
  // Otherwise, all of the song cards will glow without the distinction.
  const [playingNow, setPlayingNow] = useState<boolean>(false);
    // function sortSongsByTitle(songs: Song[]): Song[] {
    //     return [...songs].sort((a, b) => a.title.localeCompare(b.title));
    // }

    return (
        <div className={styles.songs}>
            {songs?.map((song) => (
                <SongCard
                    key={`${song.songGuid}`}
                    headingLevel={headingLevel}
                    song={song}
                    playingNow={playingNow}
                    setPlayingNow={setPlayingNow}
                />
            ))}
        </div>
    );
}

export default SongCollection;
