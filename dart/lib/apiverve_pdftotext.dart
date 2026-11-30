/// PDF to Text API client for Dart/Flutter
///
/// PDF to Text extracts the text layer of a PDF, uploaded or fetched from a URL, and returns it as plain text with the page, word and character counts. Scanned pages can be read with OCR on request (ocr=true). Paid plans add the text of each page separately, more OCR pages per call and the document metadata, such as title, author and creation date.
///
/// For more information, visit: https://apiverve.com/marketplace/pdftotext?utm_source=dart&utm_medium=referral&utm_content=readme
library apiverve_pdftotext;

export 'src/client.dart';
export 'src/models.dart';
