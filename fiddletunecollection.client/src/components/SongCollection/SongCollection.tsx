import { useState } from 'react';
import SongCard, { type Song } from '../SongCard/SongCard';
import styles from './SongCollection.module.css';

interface SongCollectionProps {
    headingLevel: 1 | 2 | 3 | 4 | 5 | 6;
    songs: Song[];
}

function SongCollection({ headingLevel, songs }: SongCollectionProps) {
    // This should probably be the ID/SongGUID of the song playing (except yoink! videos are currently identified by URL).
    // Otherwise, all of the song cards will glow without the distinction.
    const [playingNow, setPlayingNow] = useState<string | undefined>(undefined);
    // function sortSongsByTitle(songs: Song[]): Song[] {
    //     return [...songs].sort((a, b) => a.title.localeCompare(b.title));
    // }

    function handlePlayingNow(songGuid: string | undefined) {
        setPlayingNow(songGuid);
    }

    return (
        <div className={styles.songs}>
            {songs?.map((song) => (
                <SongCard
                    key={`${song.songGuid}`}
                    headingLevel={headingLevel}
                    song={song}
                    playingNow={playingNow}
                    handlePlayingNow={handlePlayingNow}
                />
            ))}
        </div>
    );
}

export default SongCollection;
