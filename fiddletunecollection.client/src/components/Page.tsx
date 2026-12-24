// import Sidebar from './Sidebar/Sidebar';
import Toolbar from './Toolbar/Toolbar';
import Index from '../pages/Index';

function Page() {
    return (
        <div className='body'>
            <Toolbar />
            <div className='content'>
                <main>
                    <Index />
                </main>
                {/* <Sidebar /> */}
            </div>
        </div>
    );
}

export default Page;
