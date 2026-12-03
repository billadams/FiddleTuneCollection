import { FontAwesomeIcon } from '@fortawesome/react-fontawesome';
import { faMagnifyingGlass } from '@fortawesome/free-solid-svg-icons';
import styles from './Toolbar.module.css';

function Toolbar() {
  return (
    <div className={styles.toolbar}>
      <div className={styles['toolbar__item']}>
        <label htmlFor='search' className={styles['search-label']}>Type <span className={styles['search-character']}>/</span> to search</label>
        <div className={styles['toolbar__search-wrapper']}>
          <FontAwesomeIcon icon={faMagnifyingGlass} className={styles['toolbar__search-icon']} />
          <input type='search' id='search' className={styles['toolbar__search']} />
        </div>
      </div>
    </div>
  );
}

export default Toolbar;