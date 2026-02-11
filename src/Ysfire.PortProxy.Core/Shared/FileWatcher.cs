using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;

namespace Ysfire.PortProxy.Shared;

public class FileWatcher : IDisposable
{
    #region Fields

    protected FileSystemWatcher watch;

    private DateTime last_load;

    #endregion Fields

    #region Constructors

    public FileWatcher(string path, SourceType source, Type targetType)
    {
        ReadFileTimeout = 10;
        Path = path;
        Source = source;
        TargetType = targetType;

        var fi = new FileInfo(path);
        watch = new FileSystemWatcher(fi.Directory.FullName, fi.Name);
        watch.EnableRaisingEvents = true;
        watch.Changed += Watch_Changed;
    }

    #endregion Constructors

    #region Delegates

    public delegate void OnErrorHandler(Exception exception);

    public delegate void ChangedHandler(FileWatcher watcher);

    #endregion Delegates

    #region Events

    public event OnErrorHandler OnError;

    public event ChangedHandler Changed;

    #endregion Events

    #region Enums

    public enum SourceType
    {
        Json,
        Xml,
        Text,
        Binary
    }

    #endregion Enums

    #region Properties

    /// <summary>
    /// the type to convert to.
    /// </summary>
    public Type TargetType { get; set; }

    /// <summary>
    /// indicating the source of the file
    /// </summary>
    public SourceType Source { get; set; }

    /// <summary>
    /// the path of the file
    /// </summary>
    public string Path { get; protected set; }

    /// <summary>
    /// the raw text of the file
    /// </summary>
    public string RawText { get; protected set; }

    /// <summary>
    /// the raw binary of the file
    /// </summary>
    public byte[] Raw { get; protected set; }

    /// <summary>
    /// the current value of the file
    /// </summary>
    public object Current { get; protected set; }

    /// <summary>
    /// in seconds, default is 10 seconds
    /// </summary>
    public int ReadFileTimeout { get; set; }

    /// <summary>
    /// default is true
    /// </summary>
    public bool Enabled { get { return watch.EnableRaisingEvents; } set { watch.EnableRaisingEvents = value; } }

    #endregion Properties

    #region Methods

    /// <summary>
    /// will load the file immediatley.
    /// </summary>
    public void Trigger()
    {
        LoadFile();
    }

    public void Save(object value)
    {
        switch (Source)
        {
            case SourceType.Json:
                {
                    var txt = value == null ? "" : Serializer.JsonSerialize(value);
                    File.WriteAllText(Path, txt);
                }
                break;

            case SourceType.Xml:
                {
                    var txt = value == null ? "" : Serializer.XmlSerialize(value);
                    File.WriteAllText(Path, txt);
                }
                break;

            case SourceType.Text:
                {
                    var txt = value == null ? "" : value.ToString();
                    File.WriteAllText(Path, txt);
                }
                break;

            case SourceType.Binary:
                {
                    var bytes = value == null ? new byte[] { 0 } : Serializer.BinarySerializeB(value);
                    File.WriteAllBytes(Path, bytes);
                }
                break;
        }
    }

    public void Dispose()
    {
        watch.Dispose();
    }

    protected void LoadFile()
    {
        if ((DateTime.Now - last_load).TotalMilliseconds < 30 || !File.Exists(Path)) return;
        var start = DateTime.Now;
        try
        {
            while (true)
            {
                try
                {
                    Raw = File.ReadAllBytes(Path);
                    last_load = DateTime.Now;
                    break;
                }
                catch
                {
                    if ((DateTime.Now - start).TotalSeconds > ReadFileTimeout) return;
                    Thread.Sleep(10);
                }
            }

            if (Source == SourceType.Binary)
            {
                if (TargetType.Equals(typeof(byte[])))
                    Current = Raw;
                else
                    Current = Serializer.BinaryDeSerializeB(TargetType, Raw);

                goto RETURN;
            }

            var encoding = Text.TryEncoding(new List<byte>(Raw));
            RawText = encoding.GetString(Raw);

            switch (Source)
            {
                case SourceType.Json:
                    Current = Serializer.JsonDeserialize(TargetType, RawText);
                    break;

                case SourceType.Xml:
                    Current = Serializer.XmlDeSerialize(TargetType, RawText);
                    break;

                case SourceType.Text:
                    if (Util.IsBasicType(TargetType))
                    {
                        Current = Util.To(RawText, TargetType);
                    }
                    break;
            }
        }
        catch (Exception ex)
        {
            if (OnError != null) OnError(ex);
            return;
        }

    RETURN:
        if (Changed != null)
        {
            //Console.WriteLine($"FileWatcher trigger at: {DateTime.Now.Millisecond}, {this.GetHashCode()}");
            Changed(this);
        }
    }

    private void Watch_Changed(object sender, FileSystemEventArgs e)
    {
        LoadFile();
    }

    #endregion Methods
}

public class FileWatcher<T> : FileWatcher
{
    #region Constructors

    public FileWatcher(string path, SourceType source) : base(path, source, typeof(T))
    {
        Current = default(T);
        base.Changed += FileWatcher_Changed;
    }

    #endregion Constructors

    #region Delegates

    public new delegate void ChangedHandler(FileWatcher<T> monitor);

    #endregion Delegates

    #region Events

    public new event ChangedHandler Changed;

    #endregion Events

    #region Properties

    public new T Current { get; protected set; }

    #endregion Properties

    #region Methods

    public void Save(T value) => base.Save(value);

    private void FileWatcher_Changed(FileWatcher monitor)
    {
        Current = Util.To<T>(base.Current);
        if (Changed != null)
        {
            //Console.WriteLine($"FileWatcher<T> trigger at: {DateTime.Now.Millisecond}, {this.GetHashCode()}");
            Changed(this);
        }
    }

    #endregion Methods
}