import ReactPlayer from 'react-player';

interface VideoPlayerProps {
    url: string;
}

function VideoPlayer({ url }: VideoPlayerProps) {
    return <ReactPlayer src={url} />;
}

export default VideoPlayer;
