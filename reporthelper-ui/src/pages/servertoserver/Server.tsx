import React from "react";
import './Server.css'
import ReportFrom from "../../components/ServerComponents/ReportFrom/ReportFrom";
import ReportTo from "../../components/ServerComponents/ReportTo/ReportTo";
import Progress from "../../components/ServerComponents/Progress/Progress";
export default function Server() {
  return (
    <div className="server-layout">
      <div className="panel left"><ReportFrom /></div>
      <div className="panel right"><ReportTo /></div>
      <div className="panel bottom"><Progress /></div>
    </div>
  );
}
