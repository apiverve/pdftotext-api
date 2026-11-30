using System;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;

namespace APIVerve.API.PDFtoText
{
    /// <summary>
    /// Query options for the PDF to Text API
    /// </summary>
    public class PDFtoTextQueryOptions
    {
        /// <summary>
        /// The PDF file to read (up to 10 MB), or a public PDF URL. GitHub, Google Drive and Dropbox share links are turned into their direct download, and a missing https:// is added
        /// </summary>
        [JsonProperty("pdf")]
        public string Pdf { get; set; }

        /// <summary>
        /// Read pages that have no text layer (scanned pages) with OCR. Pages with a text layer keep it. 1 page per call on the Free plan, 3 on paid plans. Each OCR page is billed as one more call. Off when omitted
        /// </summary>
        [JsonProperty("ocr")]
        public bool? Ocr { get; set; }

        /// <summary>
        /// OCR language, one or more of en, es, fr, de, pt, it, nl, ru, ja, zh, ko, ar, hi separated by commas, such as de,fr. English when omitted; used only with ocr
        /// </summary>
        [JsonProperty("language")]
        public string Language { get; set; }
    }
}
