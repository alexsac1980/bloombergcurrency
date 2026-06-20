Imports System.Data.SqlClient
Imports System.IO
Imports System.Text
Imports System.Net
Imports System.Collections.Generic
Imports System.MarshalByRefObject
Imports System.IO.Stream
Imports System.IO.Compression
Imports System.IO.Compression.GZipStream

Public Class Form1
    Private BloombergRequestPath As String = "P:\Bloomberg\FilesFromBuilder\"
    Private BloombergOutputPath As String = "P:\Bloomberg\Data\"
    Private ApplicationPath As String = UCase(Directory.GetCurrentDirectory) + "\"
    Private Sub StartFTPDownload()
        If File.Exists(BloombergOutputPath + "blgIndexEOD.out.src") Then File.Delete(BloombergOutputPath + "blgIndexEOD.out.src")
        If File.Exists(BloombergOutputPath + "PraedictaCRNCY.out.gz") Then File.Delete(BloombergOutputPath + "PraedictaCRNCY.out.gz")
        If File.Exists(BloombergOutputPath + "PraedictaCRNCY.out") Then File.Delete(BloombergOutputPath + "PraedictaCRNCY.out")

        Cursor = Cursors.WaitCursor
        Dim targetFile As String = "PraedictaCRNCY.req"
        Dim sourceFile As String = BloombergRequestPath + "PraedictaCRNCY.req"
        Dim host As String = "ftp://bfmrr.bloomberg.com/"
        Dim username As String = "dl784800"
        Dim password As String = "A8pYPejI"

        Dim ftp As FTPclient = New FTPclient(host, username, password)
        Dim r As Integer
        Dim Files As List(Of String) = ftp.ListDirectory("/PraedictaCRNCY.*")
        Application.DoEvents()
        For r = 0 To Files.Count - 1
            ftp.FtpDelete(Files(r))
            Application.DoEvents()
        Next r
        ftp.Upload(sourceFile, targetFile)
        Application.DoEvents()

        Dim TimeSource As DateTime = Now.ToLocalTime
        Dim SecondCounter As DateTime = TimeSource
        Do While True
            Dim s As Integer = DateDiff(DateInterval.Second, TimeSource, Now.ToLocalTime)
            If s > 30 Then
                If s > 30 Then
                    If ftp.FtpFileExists("PraedictaCRNCY.out.gz") Then
                        ftp.Download("PraedictaCRNCY.out.gz", BloombergOutputPath + "PraedictaCRNCY.out.src", True)
                        Application.DoEvents()
                        Exit Do
                    End If
                    TimeSource = Now.ToLocalTime
                End If
            End If
            Application.DoEvents()
        Loop
        Application.DoEvents()

        'Dim srcFile As String = BloombergOutputPath + "PraedictaCRNCY.out.src"
        'Dim tgtFile As String = BloombergOutputPath + "PraedictaCRNCY.out.gz"
        'If File.Exists(srcFile) Then
        '    Dim myProcess As Process = New Process()
        '    Try
        '        myProcess.StartInfo = New ProcessStartInfo(ApplicationPath + "des.exe")
        '        myProcess.StartInfo.UseShellExecute = False
        '        myProcess.StartInfo.CreateNoWindow = True
        '        myProcess.StartInfo.Arguments = "-D -u -k ""X3pA)=<-"" " + srcFile + " " + tgtFile
        '        myProcess.StartInfo.RedirectStandardError = True
        '        myProcess.Start()
        '        myProcess.WaitForExit()
        '        Application.DoEvents()

        '    Catch ex As Exception
        '        Stop
        '    End Try
        '    myProcess.Dispose()
        '    If File.Exists(tgtFile) Then
        '        Dim directorySelected As DirectoryInfo = New DirectoryInfo(BloombergOutputPath)
        '        Dim fileToDecompress As FileInfo = New FileInfo(tgtFile)
        '        Decompress(fileToDecompress)
        '    End If
        'End If

        Dim FilesNew As List(Of String) = ftp.ListDirectory("/PraedictaCRNCY.*")
        Application.DoEvents()
        For r = 0 To FilesNew.Count - 1
            ftp.FtpDelete(FilesNew(r))
            Application.DoEvents()
        Next r

        'If File.Exists(BloombergOutputPath + "PraedictaCRNCY.out") Then BloombergDataLoad(BloombergOutputPath + "PraedictaCRNCY.out")

        Cursor = Cursors.Default
        Application.DoEvents()
    End Sub
    Private Sub Decompress(ByVal fileToDecompress As FileInfo)
        Using originalFileStream As FileStream = fileToDecompress.OpenRead()
            Dim currentFileName As String = fileToDecompress.FullName
            Dim newFileName = currentFileName.Remove(currentFileName.Length - fileToDecompress.Extension.Length)
            Using decompressedFileStream As FileStream = File.Create(newFileName)
                Using decompressionStream As GZipStream = New GZipStream(originalFileStream, CompressionMode.Decompress)
                    decompressionStream.CopyTo(decompressedFileStream)
                End Using
            End Using
        End Using
    End Sub
    Private Sub BloombergDataLoad(ByVal FileName As String)
        Dim dt As DataTable = New DataTable()
        dt.Columns.Add(New DataColumn("Ticker", GetType(String)))
        dt.Columns.Add(New DataColumn("Date", GetType(Date)))
        dt.Columns.Add(New DataColumn("Value", GetType(Single)))

        Dim ASCII As Encoding = Encoding.GetEncoding(866)
        Dim Fs As FileStream = New FileStream(FileName, FileMode.Open, FileAccess.Read, FileShare.Read)
        Dim Sr As StreamReader = New StreamReader(Fs, ASCII)
        Dim strText As String
        Do While Sr.Peek() >= 0
            strText = UCase(Trim$(Sr.ReadLine)).ToUpper
            If strText = "END-OF-DATA" Then GoTo nextline
            Dim ms() As String = strText.Split("|")
            If UBound(ms) <> 3 Then GoTo nextline
            If ms(0) = "START SECURITY" Or ms(0) = "END SECURITY" Then GoTo nextline
            dt.Rows.Add(dt.NewRow)
            dt.Rows(dt.Rows.Count - 1).Item("Ticker") = ms(0).Replace("INDEX", "").Replace("CURNCY", "").Replace("CMDTY", "").Trim
            dt.Rows(dt.Rows.Count - 1).Item("Date") = DateSerial(CInt(ms(1).Substring(6, 4)), CInt(ms(1).Substring(0, 2)), CInt(ms(1).Substring(3, 2)))
            dt.Rows(dt.Rows.Count - 1).Item("Value") = ms(2)
nextline:
        Loop
        Sr.Close()
        Fs.Close()

        'dtgData.DataSource = dt

    End Sub
    Private Sub btnClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub

    Private Sub frmBlgEOD_Load(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Me.Left = CInt((Screen.PrimaryScreen.WorkingArea.Width - Me.Width) / 2)
        Me.Top = CInt((Screen.PrimaryScreen.WorkingArea.Height - Me.Height) / 2)
        Application.DoEvents()
    End Sub
     
    '    Private Sub btnSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSave.Click
    '        If txtIndexID.Text.Trim = "" Then GoTo err
    '        If Not IsNumeric(txtIndexID.Text) Then GoTo err
    '        If txtTicker.Text.Trim = "" Then GoTo err
    '        txtTicker.Text = txtTicker.Text.Trim.ToUpper
    '        Application.DoEvents()
    '        Dim IndexID As Integer = CInt(txtIndexID.Text)
    '        Dim Ticker As String = txtTicker.Text
    '        Dim IndexName As String = txtIndexName.Text.Trim
    '        Application.DoEvents()
    '        Dim cmdStr As String = "IF EXISTS(SELECT index_id FROM dbo.blgIndexList WHERE index_id = " + CStr(IndexID) + ") " & _
    '                               "UPDATE dbo.blgIndexList SET name_hebrew = N'" + IndexName + "', ticker = N'" + Ticker + "' WHERE index_id = " + CStr(IndexID) + _
    '                               " ELSE " & _
    '                               "INSERT INTO dbo.blgIndexList (index_id, name_hebrew, ticker, valid) " & _
    '                               "VALUES (" + CStr(IndexID) + ", N'" + IndexName + "', N'" + Ticker + "', " + CStr(IndexID) + " )"
    '        ExecuteQuery(cmdStr, SQLCommon)
    '        Application.DoEvents()
    '        LoadIndexList()
    '        Exit Sub
    'err:
    '        MsgBox("Error. Check Data and Try Again", MsgBoxStyle.Critical + MsgBoxStyle.OkOnly)
    '    End Sub
    'Private Sub btnStart_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnFTP.Click
    '    'If dtpStart.Value > dtpLast.Value Then dtpStart.Value = dtpLast.Value
    '    Dim FileText As String = "START-OF-FILE" + vbCr + vbLf

    '    FileText = FileText + "FIRMNAME = dl784800" + vbCr + vbLf
    '    FileText = FileText + "COMPRESS = yes" + vbCr + vbLf
    '    FileText = FileText + "FILETYPE = pc" + vbCr + vbLf
    '    'FileText = FileText + "DATERANGE = " + Format(dtpStart.Value, "yyyyMMdd") + "|" + Format(dtpLast.Value, "yyyyMMdd") + vbCr + vbLf
    '    FileText = FileText + "PROGRAMNAME = gethistory" + vbCr + vbLf

    '    FileText = FileText + "START-OF-FIELDS" + vbCr + vbLf
    '    FileText = FileText + "PX_LAST" + vbCr + vbLf
    '    FileText = FileText + "END-OF-FIELDS" + vbCr + vbLf
    '    FileText = FileText + "START-OF-DATA" + vbCr + vbLf

    '    'Dim r As Integer
    '    'For r = 0 To dtgIndex.Rows.Count - 1
    '    '    FileText = FileText + CStr(dtgIndex.Item(2, r).Value) + "  Index" + vbCr + vbLf
    '    'Next r

    '    FileText = FileText + "END-OF-DATA" + vbCr + vbLf
    '    FileText = FileText + "END-OF-FILE"
    '    Application.DoEvents()

    '    'txtReq.Text = FileText
    '    Application.DoEvents()
    '    Dim ASCII As Encoding = Encoding.GetEncoding(1255)
    '    Dim FileName As String = BloombergRequestPath + "blgIndexEOD.req"
    '    If File.Exists(FileName) Then File.Delete(FileName)
    '    Dim Fs As FileStream = New FileStream(FileName, FileMode.Create)
    '    Dim sw As StreamWriter = New StreamWriter(Fs, ASCII)
    '    sw.WriteLine(FileText)
    '    sw.Close()
    '    Fs.Close()

    'End Sub
    Private Sub btnFTP_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnFTP.Click
        StartFTPDownload()
    End Sub

    
End Class
