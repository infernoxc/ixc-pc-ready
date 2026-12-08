# Crash Center

[All pages](README.md) | [Download](https://github.com/infernoxc/ixc-pc-ready/releases/latest)

Reads the last 30 days of Windows logs and explains crashes in plain words.

**What it does not do:** It changes nothing and sends nothing anywhere.

**How to undo:** 

## On this page

**Sections of this page:** [Likely causes](#sec-likely-causes), [What looks mismatched on this PC](#sec-what-looks-mismatched-on-this-pc), [Crashes by app](#sec-crashes-by-app), [Events](#sec-events), [Log sources](#sec-log-sources), [Overlay software running now](#sec-overlay-software-running-now)

[The code that makes the changes](#code)

## Sections of this page

<a name="sec-likely-causes"></a>
### Likely causes

Ranked guesses from your logs and hardware.

- **Does not:** They are guesses, not proof. Nothing is changed.
- **Undo:** 

<a name="sec-what-looks-mismatched-on-this-pc"></a>
### What looks mismatched on this PC

Hardware or settings worth checking.

- **Does not:** Nothing is changed.
- **Undo:** 

<a name="sec-crashes-by-app"></a>
### Crashes by app

Crash records grouped by program.

- **Does not:** Nothing is changed.
- **Undo:** 

<a name="sec-events"></a>
### Events

The individual log records.

- **Does not:** Nothing is changed.
- **Undo:** 

<a name="sec-log-sources"></a>
### Log sources

Which Windows logs could be read.

- **Does not:** Nothing is changed.
- **Undo:** 

<a name="sec-overlay-software-running-now"></a>
### Overlay software running now

Overlay programs found running.

- **Does not:** Nothing is closed.
- **Undo:** 

<a name="code"></a>
## The code that makes the changes

Copied from the source of version 1.3.0. Open a block to read it, or follow the link to the file on GitHub.

<details>
<summary><code>CrashKit.Query</code> in Feature_Crash.cs, lines 83-83</summary>

[Open on GitHub](https://github.com/infernoxc/ixc-pc-ready/blob/5a32e873117ff1c4eaf2f882e1aa14010a0b6602/src/Feature_Crash.cs#L83)

```csharp
static List<EventData> Query(string log, string xpath, int max) { return Query(null, log, xpath, max, log); }
```

</details>

<details>
<summary><code>CrashKit.Query</code> in Feature_Crash.cs, lines 85-120</summary>

[Open on GitHub](https://github.com/infernoxc/ixc-pc-ready/blob/5a32e873117ff1c4eaf2f882e1aa14010a0b6602/src/Feature_Crash.cs#L85-L120)

```csharp
static List<EventData> Query(CrashReport rep, string log, string xpath, int max, string label)
{
    List<EventData> l = new List<EventData>();
    SourceStatus st = new SourceStatus(); st.Name = label;
    if (rep != null) rep.Sources.Add(st);
    try
    {
        EventLogQuery q = new EventLogQuery(log, PathType.LogName, xpath);
        q.ReverseDirection = true;
        using (EventLogReader r = new EventLogReader(q))
        {
            EventRecord e;
            while ((e = r.ReadEvent()) != null && l.Count < max)
            {
                try
                {
                    EventData d = new EventData();
                    d.Log = log; d.Record = e.RecordId ?? 0;
                    d.Id = e.Id; d.Time = e.TimeCreated ?? DateTime.MinValue; d.Provider = e.ProviderName;
                    foreach (EventProperty p in e.Properties) d.Props.Add(p.Value == null ? "" : p.Value.ToString());
                    try { d.Text = e.FormatDescription(); } catch { }
                    l.Add(d);
                }
                catch { }
                finally { e.Dispose(); }
            }
        }
    }
    catch (Exception ex)
    {
        Log.Err("event query " + label, ex);
        st.Error = ex is UnauthorizedAccessException ? "No permission. Run the app as administrator." : ex.Message;
    }
    st.Count = l.Count;
    return l;
}
```

</details>
