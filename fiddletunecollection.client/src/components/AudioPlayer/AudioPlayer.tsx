import { default as Rh5AudioPlayer } from 'react-h5-audio-player';
import 'react-h5-audio-player/lib/styles.css';

export interface AudioPlayerProps {
    fileName: string | undefined;
    handlePlayingNow: (value: string | undefined) => void;
}

function AudioPlayer({ fileName, handlePlayingNow }: AudioPlayerProps) {
    let audioUrl: string | undefined = undefined;
    if (fileName) {
        audioUrl = `/api/audio/stream/${fileName}`;
    }

    return (
        <Rh5AudioPlayer
            preload='metadata'
            src={audioUrl}
            onPlay={() => handlePlayingNow(fileName)}
            onPause={() => handlePlayingNow(undefined)}
            onEnded={() => handlePlayingNow(undefined)}
        />
    );
}

export default AudioPlayer;
