Imports System.IO
''' <summary>
''' This module is a new file (more separated than a region) for all the methods i need to parse through these thermncchanges bytes
''' </summary>
Module Module2ThermNCChanges

    ''' <summary>
    ''' the method that is called from module 1
    ''' </summary>
    Public Sub DoModule2()
        GetTextDataOfThermFiles()
    End Sub

    ''' <summary>
    ''' overarching method for getting the text data from the thermncchanges db
    ''' </summary>
    Private Sub GetTextDataOfThermFiles()
        ' get a list of the files from the database
        Dim result1 As DataTable = GetDatatableFromDB()
        ' write the bytes to text files
        WriteBytesToTextFiles(result1)

    End Sub

    Private Function GetDatatableFromDB() As DataTable
        Dim connstr As String = SQL_Functions1.TankTrakConnectionString
        Dim sSql As String = "
select *
from tblLogThermNCChanges
where timestamp > '2024-04-01 00:00:00.000'
and result like 'ComparedEqual: False%' and result not like '%thermfile%'
order by timestamp desc
"
        Dim result1 As DataTable = SQL_Functions1.anonQuery(connstr, sSql)
        Return result1
    End Function

    ''' <summary>
    ''' write both the sigma file and the thermwood file to text in your documents folder under ThermNCChangesTextfiles
    ''' </summary>
    ''' <param name="result1">the datatable containing both of their bytes</param>
    ''' <returns></returns>
    Private Function WriteBytesToTextFiles(result1 As DataTable) As Integer
        ' first, create the overall folder if its not there
        Dim folderstr As String = String.Format("{0}\ThermNCChangesTextfiles", Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments))
        If Not System.IO.Directory.Exists(folderstr) Then
            System.IO.Directory.CreateDirectory(folderstr)
        End If
        ' create the remnanthits folder
        Dim remnanthitsFolderstr As String = String.Format("{0}\remnanthits", folderstr)
        If Not System.IO.Directory.Exists(remnanthitsFolderstr) Then
            System.IO.Directory.CreateDirectory(remnanthitsFolderstr)
        End If
        'next, go line by line creating (and analyzing)
        For i As Integer = 0 To result1.Rows.Count - 1
            Dim cur As DataRow = result1.Rows(i)
            Dim foldername As String = String.Format("B{0}P{1}", cur!BatchID, cur!ProgramName)
            Dim fullfoldername As String = String.Format("{0}\{1}", folderstr, foldername)
            If Not System.IO.Directory.Exists(fullfoldername) Then ' only add the files if they don't already exist
                System.IO.Directory.CreateDirectory(fullfoldername)
                Dim fileOrigLoc As String = String.Format("{0}\orig.txt", fullfoldername)
                Dim origfile As Byte() = cur!OrigFile
                Using s As New FileStream(fileOrigLoc, FileMode.Append)
                    Using bw As New BinaryWriter(s)
                        For Each byte1 As Byte In origfile
                            bw.Write(byte1)
                        Next
                    End Using
                    s.Close()
                End Using
                Dim fileThermLoc As String = String.Format("{0}\therm.txt", fullfoldername)
                Dim thermfile As Byte() = cur!ThermFile
                Using s As New FileStream(fileThermLoc, FileMode.Append)
                    Using bw As New BinaryWriter(s)
                        For Each byte1 As Byte In thermfile
                            bw.Write(byte1)
                        Next
                    End Using
                    s.Close()
                End Using
            End If
            Dim hasRemnantChanges As Boolean = CompareChanges(fullfoldername, "remnant")
            If hasRemnantChanges Then
                Dim destdir As String = Path.Combine(remnanthitsFolderstr, foldername)
                CopyDirectory(fullfoldername, destdir, False, True)
            End If

        Next
        Return 0
    End Function

    ''' <summary>
    ''' sees if the files in the folder's difference contains the keyword.
    ''' specifically, counts the number of times the keyword appears in each file
    ''' </summary>
    ''' <param name="fullfoldername">the folder that contains orig.txt and therm.txt</param>
    ''' <param name="keyword">the word to search for</param>
    ''' <returns>false if the keyword appears the same number of times in each file. false if different number of times.</returns>
    Private Function CompareChanges(fullfoldername As String, keyword As String) As Boolean
        Dim keywordCAPS As String = keyword.ToUpper()
        Dim origfileloc As String = String.Format("{0}\orig.txt", fullfoldername)
        Dim origtext As String = File.ReadAllText(origfileloc)
        Dim origtextCAPS As String = origtext.ToUpper()
        Dim origtextHits As Integer = CountOccurrences(origtextCAPS, keywordCAPS)
        Dim thermfileloc As String = String.Format("{0}\therm.txt", fullfoldername)
        Dim thermtext As String = File.ReadAllText(thermfileloc)
        Dim thermtextCAPS As String = thermtext.ToUpper()
        Dim thermtextHits As Integer = CountOccurrences(thermtextCAPS, keywordCAPS)
        If thermtextHits = origtextHits Then
            Return False
        Else
            Return True
        End If
    End Function

    ''' <summary>
    ''' counts the number of occurrences that the keyword appears in the source.
    ''' this function IS case specific
    ''' </summary>
    ''' <param name="source"></param>
    ''' <param name="keyword"></param>
    ''' <returns></returns>
    Private Function CountOccurrences(source As String, keyword As String) As Integer
        Dim sep(0) As String
        sep(0) = keyword
        Dim res As String() = source.Split(sep, StringSplitOptions.None)
        Dim count As Integer = res.Length - 1
        Return count
    End Function

    ''' <summary>
    ''' copies the source directory, including files, into the destdir location
    ''' </summary>
    ''' <param name="sourceDir">full directory name of source. must exist. </param>
    ''' <param name="destDir">the full name of what the new directory will be. cannot exist. </param>
    ''' <param name="recursive">whether to include subfolders</param>
    ''' <param name="overwrite">whether to overwrite folders if they already exist</param>
    Private Sub CopyDirectory(sourceDir As String, destDir As String, recursive As Boolean, overwrite As Boolean)
        Dim dir As DirectoryInfo = New DirectoryInfo(sourceDir)
        If Not dir.Exists Then
            Throw New Exception
        End If
        Dim dirs As DirectoryInfo() = dir.GetDirectories()
        If overwrite Then
            If Directory.Exists(destDir) Then
                Directory.Delete(destDir)
            End If
        Else
            If Directory.Exists(destDir) Then
                Return
            End If
        End If
        Directory.CreateDirectory(destDir)
        For Each file1 As FileInfo In dir.GetFiles()
            Dim targetfilepath As String = Path.Combine(destDir, file1.Name)
            file1.CopyTo(targetfilepath)
        Next
        If recursive Then
            For Each subDir As DirectoryInfo In dirs
                Dim newDestDir As String = Path.Combine(destDir, subDir.Name)
                CopyDirectory(subDir.FullName, newDestDir, True, overwrite)
            Next
        End If
    End Sub


End Module
