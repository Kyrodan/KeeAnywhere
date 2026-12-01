using System;
using System.IO;
using System.Net;
using System.Threading.Tasks;
using KeeAnywhere.StorageProviders;
using KeePassLib.Serialization;

namespace KeeAnywhere.WebRequest
{
    public sealed class KeeAnywhereWebRequest : System.Net.WebRequest
    {
        private readonly IStorageProviderFileOperations _provider;
        private readonly string _itemPath;

        private RequestStream _requestStream;
        private WebResponse _response;
        private WebHeaderCollection _headers;


        public override ICredentials Credentials { get; set; }
        public override string Method { get; set; }
        public override bool PreAuthenticate { get; set; }
        public override IWebProxy Proxy { get; set; }

        // Set by KeePass from the connection property "Timeout" (milliseconds, -1 = infinite); used for opening only.
        // The requests of the storage providers time out after ProxyTools.RequestTimeout anyway,
        // so only a shorter timeout has an effect.
        private int _timeout = (int)ProxyTools.RequestTimeout.TotalMilliseconds;

        public override int Timeout
        {
            get { return _timeout; }
            set
            {
                if (value < System.Threading.Timeout.Infinite) throw new ArgumentOutOfRangeException("value");
                _timeout = value;
            }
        }

        public override WebHeaderCollection Headers
        {
            get
            {
                if (_headers == null)
                    _headers = new WebHeaderCollection();

                return _headers;
            }
            set { _headers = value; }
        }

        public KeeAnywhereWebRequest(IStorageProviderFileOperations provider, string itemPath)
        {
            if (provider == null) throw new ArgumentNullException("provider");
            if (itemPath == null) throw new ArgumentNullException("itemPath");

            _provider = provider;
            _itemPath = itemPath;
        }

        // Task.Wait throws an AggregateException, which KeePass shows as "One or more errors occurred".
        // Throw an IOException with a readable message instead (the original exception is kept as InnerException).
        private void WaitForTask(Task task, int timeout)
        {
            bool isCompleted;
            try
            {
                isCompleted = task.Wait(timeout);
            }
            catch (AggregateException ex)
            {
                var inner = ex.Flatten().InnerException ?? ex;
                throw new IOException("KeeAnywhere: " + ErrorMessageService.GetUserMessage(inner), inner);
            }

            if (!isCompleted)
            {
                var timeoutException = new TimeoutException(string.Format("No response within {0} seconds.", timeout / 1000));
                throw new IOException("KeeAnywhere: " + ErrorMessageService.GetUserMessage(timeoutException), timeoutException);
            }
        }

        public override WebResponse GetResponse()
        {
            if (_response != null) return _response;

            if (!_provider.IsCompletePathValid(_itemPath)) throw new IOException(string.Format("Path is invalid: {0}", _itemPath));

            if (this.Method == IOConnection.WrmDeleteFile)
            {
                //var isOk = Task.Run(async () => await _provider.Delete(_itemPath));

                //if (!isOk.Result)
                //throw new InvalidOperationException(string.Format("KeeAnywhere: Delete of item {0} failed.", _itemPath));

                //_response = new KeeAnywhereWebResponse();
                throw new InvalidOperationException(string.Format("KeeAnywhere: Delete item {0} not supported.", _itemPath));
            }
            else if (this.Method == IOConnection.WrmMoveFile)
            {
                ////TODO: Is check for same account needed?
                //var destUrl = new StorageUri(Headers[IOConnection.WrhMoveFileTo]);
                //var itemDestPath = destUrl.GetPath();

                //Task.Run(async () => await _provider.Move(_itemPath, itemDestPath));

                //return new KeeAnywhereWebResponse();
                throw new InvalidOperationException(string.Format("KeeAnywhere: Move item {0} not supported.", _itemPath));
            }
            else if (this.Method == WebRequestMethods.Http.Post)
            {
                var task = Task.Run(async () =>
                {
                    using (var stream = this._requestStream.GetReadableStream())
                    {
                        await _provider.Save(stream, _itemPath);
                    }
                });

                // No timeout of our own for saving: after it, KeePass reports an error but the upload continues in the
                // background - saving again could be overtaken by it and the older version would win. The HTTP requests
                // of the providers time out themselves (ProxyTools.RequestTimeout), so KeePass doesn't wait forever.
                WaitForTask(task, System.Threading.Timeout.Infinite);

                _response = new KeeAnywhereWebResponse();
            }
            else // Get File
            {
                // Issue #44: Sometimes can't load kdbx file (Dropbox, hubiC) - the content is copied into memory.
                // Copy inside the task: some providers return network streams, reading them is part of the
                // download and must be covered by the timeout (and not block the UI thread)
                var task = Task.Run(async () =>
                {
                    var stream = await _provider.Load(_itemPath);

                    var memoryStream = stream as MemoryStream;
                    if (memoryStream != null) return memoryStream;

                    using (stream)
                    {
                        memoryStream = new MemoryStream();
                        await stream.CopyToAsync(memoryStream);
                        memoryStream.Position = 0;
                        return memoryStream;
                    }
                });

                WaitForTask(task, _timeout);

                _response = new KeeAnywhereWebResponse(task.Result);
            }

            return _response;
        }

        public override Stream GetRequestStream()
        {
            if (_requestStream == null)
                _requestStream = new RequestStream(this);

            return _requestStream;
        }
    }
}