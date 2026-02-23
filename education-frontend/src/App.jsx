import { useEffect, useState } from "react";

const API = import.meta.env.VITE_API_BASE_URL;

async function apiGet(path) {
    const res = await fetch(`${API}${path}`);
    if (!res.ok) throw new Error(`GET ${path} failed: ${res.status}`);
    return res.json();
}

async function apiPost(path, body) {
    const res = await fetch(`${API}${path}`, {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify(body),
    });
    if (!res.ok) {
        const text = await res.text();
        throw new Error(`POST ${path} failed: ${res.status} ${text}`);
    }
    return res.json();
}

export default function App() {
    const [courses, setCourses] = useState([]);
    const [students, setStudents] = useState([]);
    const [error, setError] = useState("");

    const [courseTitle, setCourseTitle] = useState("");
    const [courseDescription, setCourseDescription] = useState("");

    const [firstName, setFirstName] = useState("");
    const [lastName, setLastName] = useState("");
    const [email, setEmail] = useState("");

    async function load() {
        setError("");
        try {
            const [c, s] = await Promise.all([apiGet("/courses"), apiGet("/students")]);
            setCourses(c);
            setStudents(s);
        } catch (e) {
            setError(e.message);
        }
    }

    useEffect(() => {
        load();
    }, []);

    async function createCourse(e) {
        e.preventDefault();
        setError("");
        try {
            await apiPost("/courses", { title: courseTitle, description: courseDescription || null });
            setCourseTitle("");
            setCourseDescription("");
            await load();
        } catch (e) {
            setError(e.message);
        }
    }

    async function createStudent(e) {
        e.preventDefault();
        setError("");
        try {
            await apiPost("/students", { firstName, lastName, email });
            setFirstName("");
            setLastName("");
            setEmail("");
            await load();
        } catch (e) {
            setError(e.message);
        }
    }

    return (
        <div style={{ maxWidth: 900, margin: "0 auto", padding: 16, fontFamily: "Arial, sans-serif" }}>
            <h1>EducationForEvery1 – Frontend</h1>

            <p style={{ color: "#555" }}>
                API: <code>{API}</code>
            </p>

            {error && (
                <div style={{ background: "#ffe5e5", padding: 12, borderRadius: 8, marginBottom: 12 }}>
                    <strong>Fel:</strong> {error}
                </div>
            )}

            <div style={{ display: "grid", gridTemplateColumns: "1fr 1fr", gap: 16 }}>
                <section style={{ border: "1px solid #ddd", borderRadius: 10, padding: 12 }}>
                    <h2>Kurser</h2>

                    <form onSubmit={createCourse} style={{ display: "grid", gap: 8, marginBottom: 12 }}>
                        <input value={courseTitle} onChange={(e) => setCourseTitle(e.target.value)} placeholder="Titel" required />
                        <input value={courseDescription} onChange={(e) => setCourseDescription(e.target.value)} placeholder="Beskrivning (valfri)" />
                        <button type="submit">Skapa kurs</button>
                    </form>

                    <button onClick={load} style={{ marginBottom: 12 }}>Uppdatera</button>

                    <ul>
                        {courses.map((c) => (
                            <li key={c.id}>
                                <strong>{c.title}</strong> {c.description ? `– ${c.description}` : ""}
                            </li>
                        ))}
                    </ul>
                </section>

                <section style={{ border: "1px solid #ddd", borderRadius: 10, padding: 12 }}>
                    <h2>Studenter</h2>

                    <form onSubmit={createStudent} style={{ display: "grid", gap: 8, marginBottom: 12 }}>
                        <input value={firstName} onChange={(e) => setFirstName(e.target.value)} placeholder="Förnamn" required />
                        <input value={lastName} onChange={(e) => setLastName(e.target.value)} placeholder="Efternamn" required />
                        <input value={email} onChange={(e) => setEmail(e.target.value)} placeholder="Email" required />
                        <button type="submit">Skapa student</button>
                    </form>

                    <button onClick={load} style={{ marginBottom: 12 }}>Uppdatera</button>

                    <ul>
                        {students.map((s) => (
                            <li key={s.id}>
                                {s.firstName} {s.lastName} – <code>{s.email}</code>
                            </li>
                        ))}
                    </ul>
                </section>
            </div>

            <p style={{ marginTop: 16, color: "#777" }}>
                (Minimal frontend för att visa att API + datalagring fungerar.)
            </p>
        </div>
    );
}