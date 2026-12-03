import { useState, useRef, useEffect } from 'react';
import { FontAwesomeIcon } from '@fortawesome/react-fontawesome';
import { faMagnifyingGlass } from '@fortawesome/free-solid-svg-icons';
import styles from './Toolbar.module.css';

function Toolbar() {
  const [searchHasFocus, setSearchHasFocus] = useState(false);

  const searchRef = useRef(null);

  useEffect(() => {
  // Set up event listener for '/' keypress to focus on the search input.
  
  return () => {
    // Clean up the event listener when the component unmounts.
  };
}, []);

  function handleSearchFocus() {
    setSearchHasFocus(true)
  }

  function handleSearchBlur() {
    setSearchHasFocus(false);
  }

  return (
    <div className={styles.toolbar}>
      <div className={styles['toolbar__item']}>
        <label htmlFor='search' className={`${styles['search-label']} ${searchHasFocus ? styles['search--has-focus'] : ''}`}>Type <span className={styles['search-character']}>/</span> to search</label>
        <div className={styles['toolbar__search-wrapper']}>
          <FontAwesomeIcon icon={faMagnifyingGlass} className={styles['toolbar__search-icon']} />
          <input ref={searchRef} type='search' id='search' className={styles['toolbar__search']} onBlur={() => handleSearchBlur()} onFocus={() => handleSearchFocus()} />
        </div>
      </div>
    </div>
  );
}

export default Toolbar;