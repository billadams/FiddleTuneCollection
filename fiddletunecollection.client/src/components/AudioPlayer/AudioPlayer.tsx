import { default as Rh5AudioPlayer } from 'react-h5-audio-player';
import 'react-h5-audio-player/lib/styles.css';

export interface AudioPlayerProps {
    fileName: string;
    setPlayingNow: (value: boolean) => void;
}

function AudioPlayer({ fileName, setPlayingNow }: AudioPlayerProps) {
    const audioUrl = `/api/audio/stream/${fileName}`;

    return (
        <Rh5AudioPlayer src={audioUrl} onPlay={() => setPlayingNow(true)} onPause={() => setPlayingNow(false)} />
    );
}

export default AudioPlayer;
