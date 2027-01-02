import { useState, useRef, useEffect } from 'react';
import { FontAwesomeIcon } from '@fortawesome/react-fontawesome';
import { faMagnifyingGlass } from '@fortawesome/free-solid-svg-icons';
import styles from './Toolbar.module.css';

function Toolbar() {
    const [searchHasFocus, setSearchHasFocus] = useState<boolean>(false);

    const searchRef = useRef<HTMLInputElement>(null);
    const toolbarRef = useRef<HTMLDivElement>(null);

    useEffect(() => {
        const handleKeyDown = (event: KeyboardEvent) => {
            // Forward slash '/' key press to focus the search input.
            if (event.key === '/') {
                event.preventDefault();
                searchRef.current?.focus();
            }
        };

        window.addEventListener('keydown', handleKeyDown);
        return () => window.removeEventListener('keydown', handleKeyDown);
    }, []);

    useEffect(() => {
        const handleScroll = () => {
            const toolbar = toolbarRef?.current?.getBoundingClientRect();

            if (!toolbar) {
                return;
            }

            const hasCssStickyClass = toolbarRef.current?.classList.contains(
                `${styles['toolbar--isSticky']}`
            );

            if (toolbar.top <= 0 && !hasCssStickyClass) {
                toolbarRef.current?.classList.add(
                    `${styles['toolbar--isSticky']}`
                );
            }

            if (toolbar.top > 0 && hasCssStickyClass) {
                toolbarRef.current?.classList.remove(
                    `${styles['toolbar--isSticky']}`
                );
            }
        };

        window.addEventListener('scroll', handleScroll);
        return () => window.removeEventListener('scroll', handleScroll);
    }, []);

    function handleSearchFocus(): void {
        setSearchHasFocus(true);
    }

    function handleSearchBlur(): void {
        setSearchHasFocus(false);
    }

    return (
        <div ref={toolbarRef} className={`${styles.toolbar}`}>
            <div className={styles['toolbar__item']}></div>
            <div className={styles['toolbar__item']}>
                <label
                    htmlFor='search'
                    className={`${styles['search-label']} ${searchHasFocus ? styles['search--has-focus'] : ''}`}
                >
                    Type <span className={styles['search-character']}>/</span>{' '}
                    to search
                </label>
                <div className={styles['toolbar__search-wrapper']}>
                    <FontAwesomeIcon
                        icon={faMagnifyingGlass}
                        className={styles['toolbar__search-icon']}
                    />
                    <input
                        ref={searchRef}
                        type='search'
                        id='search'
                        className={styles['toolbar__search']}
                        onBlur={() => handleSearchBlur()}
                        onFocus={() => handleSearchFocus()}
                    />
                </div>
            </div>
        </div>
    );
}

export default Toolbar;
