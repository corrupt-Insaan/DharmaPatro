$ErrorActionPreference = "Stop"
$src = "E:\Project1\WebApplication3\DharmaPatro_BIT_Internship_Report.docx"
$docOut = "E:\Project1\WebApplication3\DharmaPatro_BIT_Internship_Report.doc"
$pdfOut = "E:\Project1\WebApplication3\_preview.pdf"

$word = New-Object -ComObject Word.Application
$word.Visible = $false
$word.DisplayAlerts = 0
try {
    $doc = $word.Documents.Open($src, [ref]$false, [ref]$false)

    # update every field (TOC, lists, page numbers)
    $doc.Fields.Update() | Out-Null
    foreach ($t in $doc.TablesOfContents) { $t.Update() }
    $doc.Repaginate()

    # page count
    $pages = $doc.ComputeStatistics(2)   # wdStatisticPages
    Write-Output "PAGES:$pages"

    # export a PDF for visual verification
    $doc.SaveAs2($pdfOut, 17)            # wdFormatPDF
    Write-Output "PDF_SAVED"

    # save a real .doc (Word 97-2003)
    $doc.SaveAs2($docOut, 0)             # wdFormatDocument
    Write-Output "DOC_SAVED"

    $doc.Close(0)
}
finally {
    $word.Quit()
    [System.Runtime.InteropServices.Marshal]::ReleaseComObject($word) | Out-Null
}
Write-Output "DONE"
