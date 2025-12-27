import React,{useState} from "react";
import './Connect.css'
export default function Connect() {
  const [form, setForm] = useState({
    serverUrl: "",
    reportPath: "",
    username: "",
    password: "",
    domain: "",
    authType: "windows",
  });

  const handleChange = (
    e: React.ChangeEvent<HTMLInputElement | HTMLSelectElement>
  ) => {
    setForm({ ...form, [e.target.name]: e.target.value });
  };

  const handleSubmit = (e: React.FormEvent) => {
    e.preventDefault();
    console.log("SSRS Connection Payload", form);
    // call backend API here
  };
  return (
    <div className="ssrs-wrapper">
      <form className="ssrs-form" onSubmit={handleSubmit}>
        <h2>Connect to SSRS</h2>

        <div className="form-group">
          <label>SSRS Server URL</label>
          <input
            name="serverUrl"
            placeholder="https://server/ReportServer"
            onChange={handleChange}
            required
          />
        </div>

        <div className="form-group">
          <label>Report Path</label>
          <input
            name="reportPath"
            placeholder="/Reports/SalesSummary"
            onChange={handleChange}
            required
          />
        </div>

        <div className="form-row">
          <div className="form-group">
            <label>Username</label>
            <input name="username" onChange={handleChange} />
          </div>

          <div className="form-group">
            <label>Password</label>
            <input type="password" name="password" onChange={handleChange} />
          </div>
        </div>

        <div className="form-row">
          <div className="form-group">
            <label>Domain</label>
            <input
              name="domain"
              placeholder="Optional"
              onChange={handleChange}
            />
          </div>

          <div className="form-group">
            <label>Auth Type</label>
            <select name="authType" onChange={handleChange}>
              <option value="windows">Windows</option>
              <option value="basic">Basic</option>
            </select>
          </div>
        </div>

        <button className="btn-primary">Test Connection</button>
      </form>
    </div>
  );
}
