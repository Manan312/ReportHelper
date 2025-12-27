import React from "react";
import Server from "../pages/servertoserver/Server";
import Download from "../pages/downloadall/DownloadAll";
import DownloadSpecific from "../pages/downloadspecific/DownloadSpecific";
import Upload from "../pages/upload/Upload";
import { Route, BrowserRouter as Router, Routes } from "react-router-dom";
import Navbar from "../components/navbar/Navbar";

export default function AppRouter() {
  return (
    <div>
        <Router>
            <Navbar />
            <Routes>
                <Route path="/" element={<Server />} />
                <Route path="/download" element={<Download />} />
                <Route path="/download-specific" element={<DownloadSpecific />} />
                <Route path="/upload" element={<Upload />} />
            </Routes>
        </Router>
    </div>
  );
}
