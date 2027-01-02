import AudioPlayer from '../AudioPlayer/AudioPlayer';
import Heading from '../Heading/Heading';
import FileDownloadDropdown from '../FileDownloadDropdown/FileDownloadDropdown';
import VideoPlayer from '../VideoPlayer/VideoPlayer';
import defaultCoverArt from '../../assets/music-note-background.jpg';
import styles from './SongCard.module.css';

// @ts-ignore
interface Link {
    href: string;
    target: '_blank';
}

interface IVideo {
    url: string;
}

interface IFile {
    fileName: string;
}

interface IFileResource {
    resourceTitle: string;
    resourceTypeID: number;
    resourceType: string;
}

interface AudioFile extends IFileResource, IFile {}
interface CoverArtFile extends IFile {}
interface SheetMusicFile extends IFileResource, IFile {}
interface Video extends IVideo {}

interface Resources {
    audioFiles?: AudioFile[];
    coverArtFile?: CoverArtFile;
    sheetMusicFiles?: SheetMusicFile[];
    video?: Video;
}

export interface Song {
    id: number;
    songGuid: string;
    title: string;
    comment?: string;
    key?: string;
    resources?: Resources;
}

export interface SongCardProps {
    headingLevel: 1 | 2 | 3 | 4 | 5 | 6;
    song: Song;
    playingNow: string | undefined;
    handlePlayingNow: (value: string | undefined) => void;
}

function SongCard({
    headingLevel,
    song,
    playingNow,
    handlePlayingNow,
}: SongCardProps) {
    return (
        <div
            className={`${styles.card} ${song.resources?.video?.url ? styles.videoCard : ''} ${playingNow && (playingNow === song.resources?.audioFiles?.[0]?.fileName || playingNow === song.resources?.video?.url) ? styles.playingNow : ''}`}
            key={`${song.title}-${song.id}`}
        >
            {song.resources?.video?.url ? (
                <div className={styles.videoWrapper}>
                    <VideoPlayer
                        url={song.resources.video.url}
                        handlePlayingNow={handlePlayingNow}
                    />
                </div>
            ) : (
                <div className={styles.imageWrapper}>
                    {song.resources?.coverArtFile?.fileName ? (
                        <img
                            src={song.resources.coverArtFile.fileName}
                            alt={`${song.title} cover art`}
                            className={styles.coverArt}
                            width='275'
                            height='220'
                        />
                    ) : (
                        <img
                            src={defaultCoverArt}
                            alt='Default cover art'
                            className={styles.coverArt}
                            width='275'
                            height='220'
                        />
                    )}
                </div>
            )}
            <Heading
                text={song.title}
                headingLevel={headingLevel}
                classNames={styles.heading}
            />
            <div className={styles.body}>
                {/*                {song.filters && song.filters.length > 0 ? (
                    <div className={styles.metadata}>
                        {song.filters.map((filter) => (
                            <span key={`${filter.name}-${filter.value}`}>
                                {filter.name}: {filter.value}
                            </span>
                        ))}
                    </div>
                ) : null} */}
                {song.resources?.audioFiles &&
                song.resources.audioFiles.length > 0 ? (
                    <div className={styles.audioPlayer}>
                        {/* TODO: Temporary single file implementation for simplicity. */}
                        <AudioPlayer
                            fileName={song.resources.audioFiles?.[0]?.fileName}
                            handlePlayingNow={handlePlayingNow}
                        />
                    </div>
                ) : (
                    <div className={styles.audioPlayer} inert>
                        <AudioPlayer
                            fileName={undefined}
                            handlePlayingNow={handlePlayingNow}
                        />
                    </div>
                )}
                {song.resources?.sheetMusicFiles &&
                song.resources.sheetMusicFiles.length > 0 ? (
                    <FileDownloadDropdown
                        options={song.resources.sheetMusicFiles.map(
                            (sheetMusic) => ({
                                filename: sheetMusic.fileName,
                                resourceTitle: sheetMusic.resourceTitle,
                                url: `api/file/download/${sheetMusic.fileName}`,
                            })
                        )}
                    />
                ) : null}
            </div>
        </div>
    );
}

export default SongCard;
