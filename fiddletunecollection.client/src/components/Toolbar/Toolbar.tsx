import styles from './Toolbar.module.css';

function Toolbar() {
  return (
    <div className={styles.toolbar}>
      <div className='toolbar__item'>
        <label htmlFor='search'>Search</label>
        <input type='search' id='search' placeholder='Search...' />
      </div>
    </div>
  );
}

export default Toolbar;