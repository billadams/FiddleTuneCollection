import { FontAwesomeIcon } from '@fortawesome/react-fontawesome';
import { faMagnifyingGlass } from '@fortawesome/free-solid-svg-icons';
import styles from './Toolbar.module.css';

function Toolbar() {
  return (
    <div className={styles.toolbar}>
      <div className='toolbar__item'>
        <label htmlFor='search'>Search</label>
        <div className={styles['toolbar__search-wrapper']}>
        <FontAwesomeIcon icon={faMagnifyingGlass} className={styles['toolbar__search-icon']} />
          <input type='search' id='search' className={styles['toolbar__search']} />
        </div>
      </div>
    </div>
  );
}

export default Toolbar;