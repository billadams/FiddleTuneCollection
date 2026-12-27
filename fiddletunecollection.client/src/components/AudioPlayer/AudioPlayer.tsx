import { default as Rh5AudioPlayer } from 'react-h5-audio-player';
import 'react-h5-audio-player/lib/styles.css';

export interface AudioPlayerProps {
    fileName: string;
}

function AudioPlayer({ fileName }: AudioPlayerProps) {
    const audioUrl = `/api/audio/stream/${fileName}`;

    return (
        <Rh5AudioPlayer src={audioUrl} onPlay={() => console.log('onPlay')} />
    );
}

export default AudioPlayer;
