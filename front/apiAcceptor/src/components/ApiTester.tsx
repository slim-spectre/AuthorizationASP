import { useState } from "react";
import api from "../Api/axios";

export default function ApiTester() {
  const [endpoint, setEndpoint] = useState<string>("/login");
  const [method, setMethod] = useState<string>("POST");
  const [token, setToken] = useState<string>("");
  const [body, setBody] = useState<string>("");

  const [response, setResponse] = useState<any>(null);
  const [status, setStatus] = useState<number | null>(null);
  const [error, setError] = useState<string | null>(null);
  const [loading, setLoading] = useState<boolean>(false);

  async function sendRequest() {
    setLoading(true);
    setError(null);
    setResponse(null);
    setStatus(null);

    try {
      const parsedBody = body.trim() ? JSON.parse(body) : undefined;

      const result = await api.request({
        url: endpoint,
        method: method,
        data: parsedBody,
        headers: token.trim()
          ? { Authorization: `Bearer ${token.trim()}` }
          : undefined,
      });

      setResponse(result.data);
      setStatus(result.status);


      if (result.data?.accessToken) {
        setToken(result.data.accessToken);
      }
    } catch (err: any) {
      setError(
        err.response?.data?.detail ||
          err.response?.data?.message ||
          err.message ||
          "An error occurred"
      );
      setStatus(err.response?.status || null);
    } finally {
      setLoading(false);
    }
  }

  return (
    <div style={{ display: "flex", flexDirection: "column", gap: "10px", maxWidth: "500px" }}>
      <h1>API Tester</h1>

      <input
        value={endpoint}
        onChange={(e) => setEndpoint(e.target.value)}
        placeholder="/notes"
      />

      <select value={method} onChange={(e) => setMethod(e.target.value)}>
        <option value="GET">GET</option>
        <option value="POST">POST</option>
        <option value="PUT">PUT</option>
        <option value="PATCH">PATCH</option>
        <option value="DELETE">DELETE</option>
      </select>

      <input
        value={token}
        onChange={(e) => setToken(e.target.value)}
        placeholder="Bearer Access Token (підставиться сам після /login)"
      />

      <textarea
        rows={6}
        value={body}
        onChange={(e) => setBody(e.target.value)}
        placeholder="JSON body"
      />

      <button onClick={sendRequest} disabled={loading}>
        {loading ? "Loading..." : "Send Request"}
      </button>

      {status !== null && <h3>Status: {status}</h3>}

      {error && <pre style={{ color: "red" }}>{error}</pre>}

      {response !== null && (
        <pre>{JSON.stringify(response, null, 2)}</pre>
      )}
    </div>
  );
}