import { useState, useRef, useEffect } from 'react';
import { FontAwesomeIcon } from '@fortawesome/react-fontawesome';
import {
    faChevronDown,
    faChevronUp,
    faFileArrowDown,
} from '@fortawesome/free-solid-svg-icons';
import styles from './FileDownloadDropdown.module.css';

interface DownloadOption {
    filename: string;
    resourceTitle: string;
    url: string;
}

interface FileDownloadDropdownProps {
    options: DownloadOption[];
}

function FileDownloadDropdown({ options }: FileDownloadDropdownProps) {
    const [isOpen, setIsOpen] = useState(false);
    const [downloading, setDownloading] = useState<string | null>(null);
    const dropdownRef = useRef<HTMLDivElement>(null);

    useEffect(() => {
        const handleClickOutside = (event: MouseEvent) => {
            if (
                dropdownRef.current &&
                !dropdownRef.current.contains(event.target as Node)
            ) {
                setIsOpen(false);
            }
        };

        document.addEventListener('mousedown', handleClickOutside);
        return () => {
            document.removeEventListener('mousedown', handleClickOutside);
        };
    }, []);

    const handleDownload = async (option: DownloadOption) => {
        setDownloading(option.resourceTitle);
        try {
            const response = await fetch(option.url);
            if (!response.ok) {
                throw new Error('Download failed');
            }

            const blob = await response.blob();
            const blobUrl = window.URL.createObjectURL(blob);

            const link = document.createElement('a');
            link.href = blobUrl;
            link.download = option.filename;
            document.body.appendChild(link);
            link.click();

            link.remove();
            window.URL.revokeObjectURL(blobUrl);
            setIsOpen(false);
        } catch (error) {
            console.error('Error downloading file:', error);
        } finally {
            setDownloading(null);
        }
    };

    return (
        <div ref={dropdownRef} className={styles.container}>
            {options.length === 1 ? (
                <>
                    {options.map((option) => (
                        <button
                            key={option.filename}
                            type='button'
                            role='menuitem'
                            disabled={downloading !== null}
                            onClick={() => handleDownload(option)}
                            className={styles.showDownloadsButton}
                        >
                            <FontAwesomeIcon icon={faFileArrowDown} />
                            {downloading === option.resourceTitle
                                ? 'Downloading...'
                                : 'Download Sheet Music'}
                        </button>
                    ))}
                </>
            ) : (
                <>
                    <button
                        type='button'
                        onClick={() => setIsOpen((prev) => !prev)}
                        aria-expanded={isOpen}
                        aria-haspopup='menu'
                        className={`${styles.showDownloadsButton} ${isOpen ? styles.showDownsloadsOpen : ''}`}
                    >
                        <div className={styles.showDownloadsText}>
                            Download Sheet Music
                        </div>
                        <div className={styles.showDownloadsIcon}>
                            {isOpen ? (
                                <FontAwesomeIcon icon={faChevronUp} />
                            ) : (
                                <FontAwesomeIcon icon={faChevronDown} />
                            )}
                        </div>
                    </button>
                    {isOpen ? (
                        <ul role='menu' className={styles.dropdown}>
                            {options.map((option) => (
                                <li
                                    key={option.filename}
                                    role='none'
                                    className={styles.dropdownItem}
                                >
                                    <button
                                        type='button'
                                        role='menuitem'
                                        disabled={downloading !== null}
                                        onClick={() => handleDownload(option)}
                                        className={styles.downloadFileButton}
                                    >
                                        <FontAwesomeIcon
                                            icon={faFileArrowDown}
                                        />
                                        {downloading === option.resourceTitle
                                            ? 'Downloading...'
                                            : option.resourceTitle}
                                    </button>
                                </li>
                            ))}
                        </ul>
                    ) : null}
                </>
            )}
        </div>
    );
}

export default FileDownloadDropdown;
