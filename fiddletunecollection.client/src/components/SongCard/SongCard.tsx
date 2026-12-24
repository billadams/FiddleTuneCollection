import AudioPlayer from '../AudioPlayer/AudioPlayer';
import Heading from '../Heading/Heading';
import FileDownloadDropdown from '../FileDownloadDropdown/FileDownloadDropdown';
import VideoPlayer from '../VideoPlayer/VideoPlayer';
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
    id: number;
    fileName: string;
}

interface IFileResource {
    label: string;
    downloadTypeID: number;
    downloadType: string;
}

interface AudioFile extends IFileResource, IFile {}
interface CoverArtFile extends IFileResource, IFile {}
interface SheetMusicFile extends IFileResource, IFile {}
interface Video extends IVideo {}

interface Filter {
    name: string;
    value: string;
}

export interface Song {
    id: number;
    audioFiles?: AudioFile[];
    coverArtFile?: CoverArtFile;
    filters?: Filter[];
    sheetMusicFiles?: SheetMusicFile[];
    title: string;
    video?: Video;
}

export interface SongCardProps {
    headingLevel: 1 | 2 | 3 | 4 | 5 | 6;
    song: Song;
}

function SongCard({ headingLevel, song }: SongCardProps) {
    return (
        <div className={styles.card} key={`${song.title}-${song.id}`}>
            {song.title === 'Moses Hoe Your Corn' ? (
                <div className={styles.videoWrapper}>
                    <VideoPlayer url='https://youtu.be/olWfTJ9qYkQ?si=sMGuGLDpFVVm4fvQ' />
                </div>
            ) : (
                <div className={styles.imageWrapper}>
                    {song.coverArtFile ? (
                        <img
                            src=''
                            alt={`${song.title} cover art`}
                            className={styles.coverArt}
                            width='253'
                            height='253'
                        />
                    ) : song.title === 'Moses Hoe Your Corn' ? (
                        <VideoPlayer url='https://youtu.be/olWfTJ9qYkQ?si=sMGuGLDpFVVm4fvQ' />
                    ) : (
                        <img
                            src={'https://placehold.co/275x275'}
                            alt={`${song.title} cover art`}
                            className={styles.coverArt}
                            width='253'
                            height='253'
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
                {song.filters && song.filters.length > 0 ? (
                    <div className={styles.metadata}>
                        {song.filters.map((filter) => (
                            <span key={`${filter.name}-${filter.value}`}>
                                {filter.name}: {filter.value}
                            </span>
                        ))}
                    </div>
                ) : null}
                {song.audioFiles && song.audioFiles.length > 0 ? (
                    <div className={styles.audioPlayer}>
                        {/* TODO: Temporary single file implementation for simplicity. */}
                        <AudioPlayer
                            fileName={song.audioFiles?.[0]?.fileName}
                        />
                    </div>
                ) : null}
                {song.sheetMusicFiles && song.sheetMusicFiles.length > 0 ? (
                    <FileDownloadDropdown
                        options={song.sheetMusicFiles.map((sheetMusic) => ({
                            filename: sheetMusic.fileName,
                            label: sheetMusic.label,
                            url: `api/file/download/${sheetMusic.fileName}`,
                        }))}
                    />
                ) : null}
            </div>
        </div>
    );
}

export default SongCard;
