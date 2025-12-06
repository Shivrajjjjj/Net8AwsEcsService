import { useState } from "react";

export default function App() {
    const [msg, setMsg] = useState("");

    const callApi = async () => {
        const r = await fetch("/api/hello");
        const j = await r.json();
        setMsg(`${j.message ?? j.Message ?? j.Message}: ${j.time ?? j.Time ?? new Date()}`);
    };

    return (
        <div style={{ padding: 30 }}>
            <h1>Net8Aws</h1>
            <button onClick={callApi}>Call API</button>
            <pre>{msg}</pre>
        </div>
    );
}
