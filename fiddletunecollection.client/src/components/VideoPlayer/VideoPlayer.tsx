import ReactPlayer from 'react-player';
import {
    MediaController,
    MediaControlBar,
    MediaTimeRange,
    MediaTimeDisplay,
    MediaVolumeRange,
    MediaPlaybackRateButton,
    MediaPlayButton,
    MediaSeekBackwardButton,
    MediaSeekForwardButton,
    MediaMuteButton,
    MediaFullscreenButton,
} from 'media-chrome/react';

interface VideoPlayerProps {
    url: string;
    handlePlayingNow: (value: string | undefined) => void;
}

function VideoPlayer({ url, handlePlayingNow }: VideoPlayerProps) {
    return (
        <MediaController style={{ width: '100%', aspectRatio: '16/9' }}>
            <ReactPlayer
                slot='media'
                src={url}
                controls={true}
                onPlay={() => handlePlayingNow(url)}
                onEnded={() => handlePlayingNow(undefined)}
                onPause={() => handlePlayingNow(undefined)}
                style={{ width: '100%', height: '100%' }}
            />
            <MediaControlBar>
                <MediaPlayButton />
                <MediaSeekBackwardButton seekOffset={10} />
                <MediaSeekForwardButton seekOffset={10} />
                <MediaTimeRange />
                <MediaTimeDisplay showDuration />
                <MediaMuteButton />
                <MediaVolumeRange />
                <MediaPlaybackRateButton />
                <MediaFullscreenButton />
            </MediaControlBar>
        </MediaController>
    );
}

export default VideoPlayer;
