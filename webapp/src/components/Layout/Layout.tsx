import React from 'react';
import { Outlet, Link } from 'react-router-dom';

const Layout = () => {
    return (
        <div className="d-flex flex-column" style={{ height: '100vh' }}>
            {/* Topbar */}
            <nav className="navbar navbar-expand-lg navbar-light bg-light">
                <div className="container-fluid">
                    <a className="navbar-brand" href="#">My App</a>
                    <button className="navbar-toggler" type="button" data-bs-toggle="collapse" data-bs-target="#navbarNav" aria-controls="navbarNav" aria-expanded="false" aria-label="Toggle navigation">
                        <span className="navbar-toggler-icon"></span>
                    </button>
                    <div className="collapse navbar-collapse" id="navbarNav">
                        <ul className="navbar-nav">
                            <li className="nav-item">
                                <Link className="nav-link active" to="/home">Home</Link>
                            </li>
                            <li className="nav-item">
                                <Link className="nav-link" to="/counter">Counter</Link>
                            </li>
                        </ul>
                    </div>

                    {/* User Photo and Logout */}
                    <div className="d-flex align-items-center">
                        {/* User Photo */}
                        <img
                            src="https://via.placeholder.com/40"
                            alt="User Photo"
                            className="rounded-circle me-3"
                            style={{ width: '40px', height: '40px' }}
                        />
                        {/* Logout Button */}
                        <button
                            className="btn btn-danger"
                            onClick={() => {
                                // Handle logout logic here, for example, clearing the auth token
                                console.log('Logging out...');
                            }}
                        >
                            Logout
                        </button>
                    </div>
                </div>
            </nav>

            <div className="d-flex" style={{ flex: 1 }}>
                {/* Sidebar */}
                <div className="bg-light" style={{ width: '250px', height: '100%' }}>
                    <div className="list-group">
                        {/* Home Link with Collapsible */}
                        <a
                            href="#homeSubmenu"
                            className="list-group-item list-group-item-action"
                            data-bs-toggle="collapse"
                            aria-expanded="false"
                            aria-controls="homeSubmenu"
                        >
                            Home
                        </a>
                        <div className="collapse" id="homeSubmenu">
                            <div className="list-group ms-3">
                                <Link to="/home/overview" className="list-group-item list-group-item-action">Overview</Link>
                                <Link to="/home/settings" className="list-group-item list-group-item-action">Settings</Link>
                                <Link to="/home/statistics" className="list-group-item list-group-item-action">Statistics</Link>
                            </div>
                        </div>

                        {/* Counter Link without any submenu */}
                        <Link
                            to="/counter"
                            className="list-group-item list-group-item-action"
                        >
                            Counter
                        </Link>
                    </div>
                </div>

                {/* Main Content */}
                <div className="flex-fill p-3">
                    {/* This is where child routes will be rendered */}
                    <Outlet />
                </div>
            </div>
        </div>
    );
};

export default Layout;
