Imports System.Data.SqlClient
Imports System.Data.SqlTypes
Imports System.IO
Imports System.IO.Compression
Imports System.Text
Imports System.Xml
'Imports DBFinder.DBFinderHelpers


Module Module1
    Sub Main()
        Console.WriteLine("starting...")

        'write which thing you want to do
        WindowsFileSearch()

        Console.WriteLine("Done.")
        Console.ReadKey()
    End Sub



#Region "Sigmanest GRYSMT"
    Private Sub FindSigmanestBLKSMT()
        Const rootfolder = "\\upfnasigma1\SNDATA\"
        Const texttofind = "GRNTXT"
        Dim skipfolders = {".git", "EngineeringSource", "eReport", "NC", "PARTS", "WOL", "PartSaveOutput", "WS", "Reports", "Reports90"}
        Dim listskipfullfolders As List(Of String) = New List(Of String)()
        For Each subf In skipfolders
            Dim fullskipfolder = Path.Combine(rootfolder, subf)
            listskipfullfolders.Add(fullskipfolder)
        Next
        FindSigmanestBLKSMTRecursive(rootfolder, texttofind, listskipfullfolders)
    End Sub

    Private Sub FindSigmanestBLKSMTRecursive(curfolder As String, texttofind As String, listskipfullfolders As List(Of String))
        If listskipfullfolders.Contains(curfolder) Then
            Return
        End If
        Console.WriteLine("Searching " + curfolder)
        ' check the files
        Dim listfiles = Directory.GetFiles(curfolder)
        For Each file1 In listfiles
            SearchFileForText(file1, texttofind)
        Next
        ' check the subfolders
        Dim listsubfolders = Directory.GetDirectories(curfolder)
        For Each subf1 In listsubfolders
            FindSigmanestBLKSMTRecursive(subf1, texttofind, listskipfullfolders)
        Next

    End Sub

    Private Sub SearchFileForText(fullfilename As String, text As String)
        Try
            Dim entirefiletext As String = File.ReadAllText(fullfilename)
            Dim upperentirefiletext = entirefiletext.ToUpper()
            If upperentirefiletext.Contains(text) Then
                Console.WriteLine(fullfilename)
            End If
        Catch ex As Exception
            Console.WriteLine(ex.Message)
        End Try
    End Sub
#End Region

#Region "Tim Thing"
    Private Sub TimThingAddQuoteAndComma()
        Dim srcfile As String = "C:\Users\cbaumgartner\Documents\tim order numbers.txt"
        Dim resultfile As String = "C:\Users\cbaumgartner\Documents\timordernumbersformatted.txt"
        File.WriteAllText(resultfile, "")
        Dim enum1 As IEnumerable(Of String) = File.ReadLines(srcfile)
        For Each line1 As String In enum1
            If line1.Trim() = "" Then
                Continue For
            End If
            Dim trimmedline As String = line1.Substring(4)
            Dim formattedline As String = String.Format("('{0}'), {1}", trimmedline, vbCrLf)
            File.AppendAllText(resultfile, formattedline)
        Next
    End Sub
#End Region

#Region "String Formattings"
    Private Sub TestStringFormattings()
        Dim number1 As Decimal = -0.000034
        Dim stringrep1 As String = number1.ToString("#.####")
        Dim stringrep2 As String = String.Format("{0:F4}", number1)
        Console.WriteLine(stringrep1)

        Console.WriteLine(stringrep2)
    End Sub

    Private Sub TestStringFormatting()
        Dim testdouble As Double = 42.355
        Dim teststring As String = String.Format("dkjsbf X{0:F4} Y0", testdouble)
        Console.WriteLine(teststring)
        Console.WriteLine()
        Dim text As String = GenerateSinglePassCropText(60.26, 120.26, 1, 70, -1)
        Console.Write(text)
        Dim x = 0
    End Sub

    Private Sub TestStringFormatting2()
        Dim testint As Integer = 12
        Dim teststring As String = String.Format("dkjsbf X{0:0000} Y0", testint)
        Console.WriteLine(teststring)
        Console.WriteLine()
        Dim x = 0
    End Sub
#End Region

#Region "search folder for file"
    Private Sub searchFolderForFilename()
        Dim keywords As String() = {"tool", "setup"}
        Dim root As String = "\\thermwi05\d$\"
        'Dim root As String = "C:\Machining\"
        Console.WriteLine(String.Format("Searching {0} for {1}... Starting...", root, displayStringArray(keywords)))
        searchFolderRecur(root, keywords)
    End Sub

    ' searches this folder for matches, then recursively searches subfolders
    Private Sub searchFolderRecur(folderfullpath As String, keywords As String())
        'Console.WriteLine(String.Format("Searching {0} for {1}...", folderfullpath, displayStringArray(keywords)))
        'check for a match
        Dim listfiles As String() = {}
        Try
            listfiles = IO.Directory.GetFiles(folderfullpath)
        Catch ex As Exception
            'Console.WriteLine(ex.Message)
            Return
        End Try

        For Each filename As String In listfiles
            For Each keyword As String In keywords
                If Not filename.ToUpper.Contains(keyword.ToUpper) Then
                    GoTo Skipper
                End If
            Next
            Console.WriteLine(String.Format("Match Found: {0}", filename))
Skipper:
        Next
        Dim listfolders As String() = IO.Directory.GetDirectories(folderfullpath)
        For Each subdir As String In listfolders
            searchFolderRecur(subdir, keywords)
        Next

    End Sub

    Private Function displayStringArray(stringarray As String()) As String
        Dim strbuild As StringBuilder = New StringBuilder("")
        strbuild.Append("[")
        For Each str As String In stringarray
            strbuild.Append(str)
            strbuild.Append(";")
        Next
        strbuild.Append("]")
        Return strbuild.ToString
    End Function
#End Region

#Region "copy file to share drive"
    Private Sub copyFileToShare()
        Dim origpath = "C:\Users\cbaumgartner\Documents\"
        Dim filename = "transferAcumaticaPriceDataToBasePrice.txt"
        Dim newpath = "\\WI-KSCHWEITZER1\c$\Temp\"
        CopyFileToDest2(newpath, filename, origpath)

        Console.ReadKey()

    End Sub

    Private Function CopyFileToDest(path As String, file As String, temppath As String) As Boolean
        Try
            Dim sourcefilename = String.Format("{0}{1}", temppath, file)
            Dim destfilename = String.Format("{0}{1}", path, file)
            IO.File.Copy(sourcefilename, destfilename, True)
            Console.WriteLine(String.Format("File successfully copied from {0} to {1}", temppath, path))
            Return True
        Catch ex As Exception
            Console.WriteLine(String.Format("File copy from {0} to {1} failed: {2}", temppath, path, ex.Message))
            Return False
        End Try
    End Function

    Private Function CopyFileToDest2(path As String, file As String, temppath As String) As Boolean
        Try

            Dim sourcefilename = String.Format("{0}{1}", temppath, file)
            Dim destfilename = String.Format("{0}{1}", path, file)

            Dim fiCADVault As New IO.FileInfo(sourcefilename)
            If fiCADVault.Exists Then
                fiCADVault.CopyTo(destfilename, True)
            End If
            Console.WriteLine(String.Format("File successfully copied from {0} to {1}", temppath, path))
            Return True

        Catch ex As Exception
            Console.WriteLine(String.Format("File copy from {0} to {1} failed: {2}", temppath, path, ex.Message))
            Return False
        End Try

    End Function

#End Region

#Region "get lot nos"
    Private Sub GetLotNos()
        GetLotNosToExcel("and sitecd = 30", "and shippeddate > '01-01-2021'")
    End Sub

    ' get all the plastic lot numbers for all the jobs that are 
    Private Sub GetLotNosToExcel(sPlantClause As String, sDateClause As String) ' enter these as where clauses
        Using conn As New SqlConnection(My.Settings.connTT)
            conn.Open()
            Dim sSql As String = ""
            ' get the first set of data
            Dim sSqlBuild As StringBuilder = New StringBuilder("")
            sSqlBuild.Append("select a.jobnbr, a.sitecd, a.baccountid, a.descr, a.[status], a.shippeddate, a.prodareaid, b.AcctName, p.[Description] as prodarea")
            sSqlBuild.Append(vbCrLf)
            sSqlBuild.Append("FROM [upfacusql].[AcumaticaDB].[dbo].[upfviewAcuJobs] a")
            sSqlBuild.Append(vbCrLf)
            sSqlBuild.Append("left join [upfacusql].[AcumaticaDB].[dbo].[BAccount] b on b.BAccountID = a.BAccountID and b.CompanyID = 3")
            sSqlBuild.Append(vbCrLf)
            sSqlBuild.Append("left join [UPFSQL1].[TankTrak].[dbo].[tblSlotListProdGroups] p on a.prodareaid = p.id")
            sSqlBuild.Append(vbCrLf)
            sSqlBuild.Append("where a.status = 'C'")
            sSqlBuild.Append(vbCrLf)
            sSqlBuild.Append("and p.[Description] <> 'SmallItems'")
            sSqlBuild.Append(vbCrLf)
            sSqlBuild.AppendFormat("{0} {1}", sPlantClause, sDateClause)
            sSqlBuild.Append(vbCrLf)
            sSqlBuild.Append("order by shippeddate desc")
            sSql = sSqlBuild.ToString
            Dim result As New DataTable
            Using cmd As New SqlCommand(sSql, conn)
                cmd.CommandType = CommandType.Text
                Using dataAdaptor As New SqlDataAdapter(cmd)
                    dataAdaptor.Fill(result)
                End Using
            End Using

            ' write header in excel
            Dim filename = "JRLotNumbersByJobnbr.csv"
            Dim filepath = "C:\Users\cbaumgartner\Documents\"
            Dim headertext = "Job Number,Description,Company,ShippedDate,ProdArea,FirstCutDate,Lot Numbers...," & vbCrLf
            My.Computer.FileSystem.WriteAllText(filepath & filename, headertext, False)

            ' get the second set of data for each row in the first set
            For Each r In result.Rows
                Dim jobnbr As String = r!jobnbr
                Dim descr As String = r!descr
                Dim company As String = r!AcctName
                Dim shippedstring As String = r!shippeddate
                Dim shippeddate = ParseDateString(shippedstring)
                Dim ProdArea As String = r!prodarea

                ' get the first cut date
                sSqlBuild = New StringBuilder("")
                sSqlBuild.Append("Select min(c.logtimestamp) As firstcuttime")
                sSqlBuild.Append(vbCrLf)
                sSqlBuild.Append("From [UPFSQL2].[CAMministrator].[dbo].[tblBatchData] d")
                sSqlBuild.Append(vbCrLf)
                sSqlBuild.Append("Left Join [UPFSQL1].[TankTrak].[dbo].[tblCAMLotNo] c on c.batchid = d.batchno")
                sSqlBuild.Append(vbCrLf)
                sSqlBuild.Append("where d.description like '")
                sSqlBuild.Append(jobnbr)
                sSqlBuild.Append("' + '[_]%'")
                sSql = sSqlBuild.ToString
                Dim result2 As New DataTable
                Using cmd As New SqlCommand(sSql, conn)
                    cmd.CommandType = CommandType.Text
                    Using dataAdaptor As New SqlDataAdapter(cmd)
                        dataAdaptor.Fill(result2)
                    End Using
                End Using
                Dim firstcutstring As String
                If IsDBNull(result2.Rows(0)!firstcuttime) Then
                    firstcutstring = ""
                Else
                    firstcutstring = result2.Rows(0)!firstcuttime
                End If
                Dim firstcutdate = ParseDateString(firstcutstring)

                'write what we have so far
                Dim sOut As String = String.Format("{0},{1},{2},{3},{4},{5},", ReplaceCommas(jobnbr), ReplaceCommas(descr), ReplaceCommas(company), ReplaceCommas(shippeddate), ReplaceCommas(ProdArea), ReplaceCommas(firstcutdate))
                My.Computer.FileSystem.WriteAllText(filepath & filename, sOut, True)

                'get all the lot numbers
                sSqlBuild = New StringBuilder("")
                sSqlBuild.Append("select d.batchno, d.description, c.batchid, c.programname, c.partno, c.LotNo, c.logtimestamp")
                sSqlBuild.Append(vbCrLf)
                sSqlBuild.Append("from [UPFSQL2].[CAMministrator].[dbo].[tblBatchData] d")
                sSqlBuild.Append(vbCrLf)
                sSqlBuild.Append("left join [UPFSQL1].[TankTrak].[dbo].[tblCAMLotNo] c on c.batchid = d.batchno")
                sSqlBuild.Append(vbCrLf)
                sSqlBuild.Append("where 1=1")
                sSqlBuild.Append(vbCrLf)
                sSqlBuild.Append("and d.description like '")
                sSqlBuild.Append(jobnbr)
                sSqlBuild.Append("[_]%'")
                sSqlBuild.Append(vbCrLf)
                sSqlBuild.Append("and not exists (select batchno from [UPFSQL2].[CAMministrator].[dbo].[tblBatchData] b2 where b2.timestamp > d.timestamp and d.description = b2.description)")
                sSqlBuild.Append(vbCrLf)
                sSqlBuild.Append("order by isnull(logtimestamp, '')")
                sSql = sSqlBuild.ToString
                Dim result3 As New DataTable
                Using cmd As New SqlCommand(sSql, conn)
                    cmd.CommandType = CommandType.Text
                    Using dataAdaptor As New SqlDataAdapter(cmd)
                        dataAdaptor.Fill(result3)
                    End Using
                End Using
                For Each r2 In result3.Rows
                    Dim sLotno As String
                    'Try
                    If IsDBNull(r2!LotNo) Then
                        sLotno = ""
                    Else
                        sLotno = r2!LotNo
                    End If
                    'Catch ex As Exception
                    '    sLotno = ""
                    'End Try
                    My.Computer.FileSystem.WriteAllText(filepath & filename, sLotno & ",", True)
                Next
                My.Computer.FileSystem.WriteAllText(filepath & filename, vbCrLf, True)
            Next

        End Using
    End Sub

    Private Function ParseDateString(firstcutstring) As String
        If IsDBNull(firstcutstring) OrElse firstcutstring = "" Then
            Return ""
        End If
        Dim firstcutdatetime As Date = Date.Parse(firstcutstring)
        Dim firstcutyear = firstcutdatetime.Year
        Dim firstcutmonth = firstcutdatetime.Month
        Dim firstcutday = firstcutdatetime.Day
        Dim firstcutdate = String.Format("{0}-{1}-{2}", firstcutyear, firstcutmonth, firstcutday)
        Return firstcutdate
    End Function

    Private Function ReplaceCommas(inp As String) As String
        Return inp.Replace(",", "-")
    End Function
#End Region

#Region "generate single pass crop text"
    Private Function GenerateSinglePassCropText(cursheetwidth As Double, cursheetlength As Double, cursheetthickness As Double, xcroploc As Double, ycroploc As Double) As String
        Const cropFeedRate As Integer = 400
        Const cropTool As Integer = 5
        If xcroploc <> -1 And ycroploc <> -1 Then
            Return "" ' error. don't write the crop cut
        End If
        Dim sBuild As StringBuilder = New StringBuilder("")
        sBuild.Append(vbCrLf & vbCrLf & "(CROP CUT)" & vbCrLf)
        Dim line As String = String.Format("[CALL ""TOOLCHTO.00{1}""]{0}", vbCrLf, cropTool)
        sBuild.Append(line)
        sBuild.Append("G90" & vbCrLf)
        sBuild.Append("G90G00" & vbCrLf)
        ' prevent single pass crop cuts for > 0.75
        Dim cropdepth As Double = cursheetthickness
        If cropdepth > 0.75 Then
            cropdepth = 0.75
            line = String.Format("[CROPZ=-{1:F4}]{0}", vbCrLf, cropdepth)
            sBuild.Append(line)
            sBuild.Append("G00 Z1" & vbCrLf)
            If xcroploc <> 0 Then
                line = String.Format("G00 X{1:F4} Y0{0}", vbCrLf, xcroploc)
                sBuild.Append(line)
                sBuild.Append("G01 Z[CROPZ] F220.3" & vbCrLf)
                line = String.Format("G01 X{1:F4} Y{2:F4}  F{3}.{4}{0}", vbCrLf, xcroploc, cursheetwidth + 0.5, cropFeedRate, cropTool)
                sBuild.Append(line)
            Else
                line = String.Format("G00 X0 Y{1:F4}{0}", vbCrLf, ycroploc)
                sBuild.Append(line)
                sBuild.Append("G01 Z[CROPZ] F220.3" & vbCrLf)
                line = String.Format("G01 X{2:F4} Y{1:F4}  F{3}.{4}{0}", vbCrLf, ycroploc, cursheetlength + 0.5, cropFeedRate, cropTool)
                sBuild.Append(line)
            End If
        End If
        line = String.Format("[CROPZ=-{1:F4}]{0}", vbCrLf, cursheetthickness)
        sBuild.Append(line)
        sBuild.Append("G00 Z1" & vbCrLf)
        If xcroploc <> 0 Then
            line = String.Format("G00 X{1:F4} Y0{0}", vbCrLf, xcroploc)
            sBuild.Append(line)
            sBuild.Append("G01 Z[CROPZ] F220.3" & vbCrLf)
            line = String.Format("G01 X{1:F4} Y{2:F4}  F{3}.{4}{0}", vbCrLf, xcroploc, cursheetwidth + 0.5, cropFeedRate, cropTool)
            sBuild.Append(line)
        Else
            line = String.Format("G00 X0 Y{1:F4}{0}", vbCrLf, ycroploc)
            sBuild.Append(line)
            sBuild.Append("G01 Z[CROPZ] F220.3" & vbCrLf)
            line = String.Format("G01 X{2:F4} Y{1:F4}  F{3}.{4}{0}", vbCrLf, ycroploc, cursheetlength + 0.5, cropFeedRate, cropTool)
            sBuild.Append(line)
        End If
        sBuild.Append("G00 Z1" & vbCrLf)
        Dim ret As String = sBuild.ToString()
        Return ret
    End Function

#End Region

#Region "getlistofbatchesfromqarows"
    Private Function GetListOfBatchesFromQARows(result1 As DataTable) As List(Of Integer)
        Dim listBatchesStale As List(Of Integer) = New List(Of Integer)
        For Each row1 As DataRow In result1.Rows
            Dim sHD As String = row1!helpingdata
            Dim sBatches As String = sHD.Replace("AB By PartType: ", "")
            Dim separator As Char() = {"="c, ";"c}
            Dim sParts() As String = sBatches.Split(separator)
            For i As Integer = 0 To sParts.Length - 1
                If i Mod 2 = 1 Then ' only get the batches not the descriptions
                    Dim s As String = sParts(i)
                    Dim sBatch As String = s
                    If sBatch.ToUpper.StartsWith("B") Then
                        sBatch = sBatch.Substring(1)
                    End If
                    Dim temp As Integer
                    If Integer.TryParse(sBatch, temp) Then
                        listBatchesStale.Add(temp)
                    End If
                End If
            Next
        Next
        Return listBatchesStale
    End Function

    Private Function CreateInStringFromBatches(listBatches As List(Of Integer)) As String
        Dim sBuild As StringBuilder = New StringBuilder("")
        sBuild.Append("(")
        For i As Integer = 0 To listBatches.Count - 2
            sBuild.AppendFormat("'{0}', ", listBatches(i))
        Next
        sBuild.AppendFormat("'{0}') ", listBatches(listBatches.Count - 1))
        Dim sBatchstring As String = sBuild.ToString()
        Return sBatchstring
    End Function
#End Region

#Region "KeywordsChecker"

    Private Sub KeywordsCheckerWrap()
        Dim layername As String = "Covers Fab-MAT(BLKSMT) [PNAME-T3-C2]Kit1"
        'Dim keywords As String = "(Kit1|Kit 1|Kit_1)&!(Kit10|Kit_10|Kit 10)"
        Dim keywords As String = "covers % mat % ame"
        Console.WriteLine(layername)
        'Dim bret = DoesLayernameFitKeywords(layername, keywords)

        layername = layername.ToUpper
        keywords = keywords.ToUpper
        Dim bret = DoesLayernameFitKeywordsPercent(layername, keywords)
        Console.WriteLine(bret)
    End Sub


    ''' <summary>
    ''' A recursive function that determines whether the given layer is a match for the given keywords
    ''' </summary>
    ''' <param name="layer">the layername to check</param>
    ''' <param name="keywords">the keywords to match</param>
    ''' <returns>true if it is a match, otherwise false</returns>
    Private Function DoesLayernameFitKeywords(layer As String, keywords As String) As Boolean
        ' example keywords string: (Kit1|Kit 1|Kit_1)&!(Kit10|Kit_10|Kit 10) which means any of the kit 1's but also not any of the kit 10's
        ' this is a recursive function

        ' debug
        Console.WriteLine(keywords)

        ' first, trim
        Dim layer1 As String = layer.ToUpper().Trim()
        Dim text As String = keywords.ToUpper().Trim()
        ' see if there are logical operators present in the keywords
        Dim bContainsSpecialChars As Boolean = False
        Const specialChars As String = "()&|!"
        For Each char1 As Char In specialChars
            If text.Contains(char1) Then
                bContainsSpecialChars = True
                Exit For
            End If
        Next
        ' if there are not, search for the string
        If Not bContainsSpecialChars Then
            If layer1.Contains(text) Then
                Return True
            Else
                Return False
            End If
        End If


        ' there are special chars
        ' search for the first operator
        Dim parenthesesdeep As Integer = 0 ' track whether you are inside of parenthesis
        For i As Integer = 0 To text.Length - 1
            ' i = the character of the string at its 0-i position
            Dim curchar As Char = text.Chars(i)
            If curchar = "("c Then
                parenthesesdeep += 1
            End If
            If curchar = ")"c Then
                parenthesesdeep -= 1
            End If
            If parenthesesdeep < 0 Then
                MsgBox(String.Format("Error in DoesLayernameFitKeywords : {0} : parentheses violation", text))
                Return False
            End If
            If parenthesesdeep > 0 Then
                Continue For
            End If
            ' we are not inside any parentheses right now
            If curchar = "&"c Then ' split at the first and/or
                Dim leftside As String = text.Substring(0, i)
                Dim rightside As String = text.Substring(i + 1, text.Length - i - 1)
                Dim leftsideresult As Boolean = DoesLayernameFitKeywords(layer, leftside)
                Dim rightsideresult As Boolean = DoesLayernameFitKeywords(layer, rightside)
                Dim ret As Boolean = leftsideresult And rightsideresult
                Return ret
            End If
            If curchar = "|"c Then ' split at the first and/or
                Dim leftside As String = text.Substring(0, i)
                Dim rightside As String = text.Substring(i + 1, text.Length - i - 1)
                Dim leftsideresult As Boolean = DoesLayernameFitKeywords(layer, leftside)
                Dim rightsideresult As Boolean = DoesLayernameFitKeywords(layer, rightside)
                Dim ret As Boolean = leftsideresult Or rightsideresult
                Return ret
            End If
        Next
        ' we iterated through the entire thing and there was no &/| that was valid
        Dim firstchar As Char = text.Chars(0)
        ' check for Not
        If firstchar = "!"c Then
            Dim rightside As String = text.Substring(1)
            Dim rightsideresult As Boolean = DoesLayernameFitKeywords(layer, rightside)
            Dim ret As Boolean = Not rightsideresult
            Return ret
        End If
        ' check for Parens
        If firstchar = "("c Then
            Dim lastchar As Char = text.Chars(text.Length - 1)
            If lastchar <> ")"c Then
                MsgBox(String.Format("Error in DoesLayernameFitKeywords : {0} : parentheses violation", text))
                Return False
            End If
            Dim inside As String = text.Substring(1, text.Length - 2)
            Dim insideresult As Boolean = DoesLayernameFitKeywords(layer, inside)
            Dim ret As Boolean = insideresult
            Return ret
        End If
        ' we checked everything and nothing fit
        MsgBox(String.Format("Error in DoesLayernameFitKeywords : {0} : unknown violation", text))
        Return False
    End Function

    ''' <summary>
    ''' determines if the given layer fits the description of the given keywords
    ''' </summary>
    ''' <param name="layer">the layername in which to search, already capitalized</param>
    ''' <param name="keywordtext">the text to search for, already capitalized and containing a % and no other special characters</param>
    ''' <returns>true if it fits, false if it doesn't or there was an error</returns>
    Private Function DoesLayernameFitKeywordsPercent(layer As String, keywordtext As String) As Boolean
        ' check for %
        ' (% must be used only with string literals)
        ' Ex: this & is%valid
        ' Ex: this % is % also & valid
        ' Ex: this % (is & (not | valid))

        ' check for other stupid stuuf
        Const specialChars As String = "()&|!"
        For Each char1 As Char In specialChars
            If keywordtext.Contains(char1) Then
                MsgBox(String.Format("Error in DoesLayernameFitKeywords : {0} : percent violation", keywordtext))
                Return False
            End If
        Next

        ' split the keyword
        Dim listChunks As List(Of String) = New List(Of String) ' the list of fragments
        Dim textremaining = keywordtext
        While (textremaining.Contains("%"))
            Dim firstloc As Integer = textremaining.IndexOf("%")
            Dim firsthalf As String = textremaining.Substring(0, firstloc)
            Dim secondhalf As String = textremaining.Substring(firstloc + 1, textremaining.Length - firstloc - 1)
            firsthalf = firsthalf.Trim()
            listChunks.Add(firsthalf)
            secondhalf = secondhalf.Trim()
            textremaining = secondhalf
            If firsthalf = "" Or secondhalf = "" Then
                MsgBox(String.Format("Error in DoesLayernameFitKeywords : {0} : percent violation", keywordtext))
                Return False
            End If
        End While
        listChunks.Add(textremaining)

        ' see if the layer contains all the chunks
        For Each chunk1 As String In listChunks
            If Not layer.Contains(chunk1) Then
                Return False ' if it doesnt have all the chunks, it doesn't have them all in order
            End If
        Next

        ' iterate through and see if it has them all in order
        Dim layerremaining As String = layer
        For Each chunk1 As String In listChunks
            Dim startindex As Integer = layerremaining.IndexOf(chunk1)
            If startindex = -1 Then
                Return False ' chunk not found
            End If
            ' chunk found
            Dim rightside As String = layerremaining.Substring(startindex + chunk1.Length, layerremaining.Length - chunk1.Length - startindex)
            layerremaining = rightside
        Next
        Return True
    End Function

#End Region

#Region "Windows File Search"
    Dim countFoldersAndSubfoldersSearched As Integer
    Private Sub WindowsFileSearch()
        Const startingdirectory As String = "U:\Machine_Shop\01 Jobs\AR1.4\"
        Const target As String = "CXS-A25-10 _ "
        ' case-sensitive is false
        Dim listFileExtensions As List(Of String) = New List(Of String)({".xlsx"})
        countFoldersAndSubfoldersSearched = 0
        Dim sMsg As String = String.Format("Searching {0} for {1}...", startingdirectory, target)
        Console.WriteLine(sMsg)
        recursiveSearchWindowsFile(startingdirectory, target)
        Dim sMsg2 As String = String.Format("Searched {0} Folders/subfolders. ", countFoldersAndSubfoldersSearched)
        Console.WriteLine(sMsg2)
    End Sub

    Private Sub recursiveSearchWindowsFile(sDirectory As String, sTarget As String, Optional listFileExtensions As List(Of String) = Nothing)
        ' update count folders
        countFoldersAndSubfoldersSearched += 1
        ' first, list all the files in this folder
        Dim curFolderFilelist As String() = Directory.GetFiles(sDirectory)
        For Each file1 As String In curFolderFilelist
            Dim capsfile1 As String = file1.ToUpper()
            Dim capstarget As String = sTarget.ToUpper()
            If capsfile1.Contains(capstarget) Then
                Dim sMsg As String = String.Format("Found match {0}", file1)
                'Dim sMsg As String = String.Format("Found match {0} in {1}", file1, sDirectory)
                Console.WriteLine(sMsg)
            End If
        Next
        ' next, search all subfolders
        Dim curFolderSubfolderList = Directory.GetDirectories(sDirectory)
        For Each subfolder1 As String In curFolderSubfolderList
            'If Not IsSubfolderInaccessible(subfolder1) Then
            recursiveSearchWindowsFile(subfolder1, sTarget, listFileExtensions)
            'End If
        Next
    End Sub

    Private Function IsSubfolderInaccessible(subfolder1 As String) As Boolean
        Try
            ' check if it's a system folder, such as "C:\users\cbaumgartner\documents\My Music"
            Dim attributes As FileAttributes = File.GetAttributes(subfolder1)
            If (attributes And FileAttributes.System) = FileAttributes.System Then
                'Console.WriteLine($"{subfolder1} is a system folder.")
                Return True ' skip if it's a system folder
            End If
            ' check if you have access to the access list
            If subfolder1.ToLower.EndsWith("inetpub") Or subfolder1.ToLower.EndsWith("google") Then
                Dim pause = 1
            End If
        Catch ex As Exception
            Return True
        End Try

        Try
            Dim x = File.GetAccessControl(subfolder1)
        Catch ex As Exception
            'Console.WriteLine($"Access failed for {subfolder1}.")
            Return True ' skip if it's a system folder
        End Try
        ' check if you actually have access
        Try
            Dim y = Directory.EnumerateFiles(subfolder1)
        Catch ex As Exception
            'Console.WriteLine($"Enumerate failed for {subfolder1}.")
            Return True ' skip if it's a system folder
        End Try


        Return False
    End Function

#End Region

#Region "NestedFolderContentSize"

    Private Sub NestedFolderContentSize()
        Const startingdirectory As String = "C:\robotvideos\"
        Dim cout As String = String.Format("Summing files size in {0}...", startingdirectory)
        Console.WriteLine(cout)
        ' first, create a dictionary of results
        Dim dictResults As Dictionary(Of String, Long) = New Dictionary(Of String, Long)()

        ' first, add up the size of direct files
        Dim sumDirectFileSize As Long = SumFileContentSizeDirect(startingdirectory)
        dictResults.Add(startingdirectory, sumDirectFileSize)
        'Dim sSumDirectFileSize As String = convertByteLongToReadableString(sumDirectFileSize)
        'cout = String.Format("{0} direct files: {1}", startingdirectory, sSumDirectFileSize)
        'Console.WriteLine(cout)
        ' next, get a list of all subfolders
        Dim curFolderSubfolderList = Directory.GetDirectories(startingdirectory)
        For Each subfolder1 As String In curFolderSubfolderList
            If Not IsSubfolderInaccessible(subfolder1) Then
                Dim sumSizeFolderContents As Long = ContentSizeThisFolder(subfolder1)
                'cout = String.Format("{0} : {1}", subfolder1, convertByteLongToReadableString(sumSizeFolderContents))
                'Console.WriteLine(cout)
                dictResults.Add(subfolder1, sumSizeFolderContents)
            Else

            End If

        Next
        ' Sort by value
        Dim sortedByValue = dictResults.OrderBy(Function(kvp) kvp.Value * -1)
        ' display results
        For Each entry1 In sortedByValue
            Dim name As String = entry1.Key
            Dim size1 As Long = entry1.Value
            Dim size2 As String = convertByteLongToReadableString(size1)
            Dim width = 40 ' left column width
            cout = String.Format("{0,-" & width & "} : {1}", name, size2)
            Console.WriteLine(cout)
        Next
        ' display total sum
        Dim totalsum As Long = 0
        For Each entry1 In sortedByValue
            Dim size1 As Long = entry1.Value
            totalsum += size1
        Next
        cout = String.Format("Total Size : {0}", convertByteLongToReadableString(totalsum))
        Console.WriteLine(cout)
    End Sub

    Private Function ContentSizeThisFolder(sDirectory As String) As Long
        ' add up the content of this direct folder. then recursively call on subfolders
        ' direct folder first
        Dim cursum As Long = 0
        Dim curfoldersum As Long = SumFileContentSizeDirect(sDirectory)
        cursum += curfoldersum
        ' then do subfolders
        Dim curFolderSubfolderList = Directory.GetDirectories(sDirectory)
        For Each subfolder1 As String In curFolderSubfolderList
            If Not IsSubfolderInaccessible(subfolder1) Then
                Dim sumSizeFolderContents As Long = ContentSizeThisFolder(subfolder1)
                cursum += sumSizeFolderContents
            Else

            End If
        Next
        Return cursum
    End Function

    Private Function convertByteLongToReadableString(bytes As Long) As String
        If bytes < 1024 Then
            Dim ret = String.Format("{0} bytes", bytes)
            Return ret
        ElseIf bytes < 1024 * 1024 Then
            Dim kbytes As Double = bytes / 1024.0
            Dim ret = String.Format("{0:F2} KB", kbytes)
            Return ret
        ElseIf bytes < 1024 * 1024 * 1024 Then
            Dim mbytes As Double = bytes / (1024.0 * 1024.0)
            Dim ret = String.Format("{0:F2} MB", mbytes)
            Return ret
        ElseIf bytes < 1024L * 1024 * 1024 * 1024 Then
            Dim gbytes As Double = bytes / (1024.0 * 1024.0 * 1024.0)
            Dim ret = String.Format("{0:F2} GB", gbytes)
            Return ret
        Else
            Dim gbytes As Double = bytes / (1024.0 * 1024.0 * 1024.0)
            Dim ret = String.Format("{0:F2} GB", gbytes)
            Return ret
        End If
    End Function

    Private Function SumFileContentSizeDirect(sDirectory As String) As Long
        ' first, list all the files in this folder
        Dim curFolderFilelist As String() = Directory.GetFiles(sDirectory)
        Dim sumbytes As Long = 0
        For Each file1 As String In curFolderFilelist
            sumbytes = sumbytes + GetFileSize(file1)
        Next
        Return sumbytes
    End Function

    Private Function GetFileSize(file1fullpath As String) As Long
        Dim info As New FileInfo(file1fullpath)
        ' Get length of the file.
        Dim length1 As Long
        Try
            length1 = info.Length
        Catch ex As Exception
            length1 = 0
        End Try
        ' this value is in bytes? yes
        Return length1
    End Function
#End Region

#Region "sigmanest parts cleanup fix"
    Private Sub PartsCleanupFix()

    End Sub
#End Region

#Region "CheckFolderSize"
    Private Sub CheckFolderSizes()
        'constants
        Const startingdirectory As String = "C:\"
        Const includeSubfolders As Boolean = True
        Dim mindisplay As Long = 1024L * 1024L * 1024 * 5

        Dim sMsg As String = String.Format("Summing filesize in {0} ...", startingdirectory)
        Console.WriteLine(sMsg)
        Dim ret As Double = SumFolderSize(startingdirectory, includeSubfolders, mindisplay)
    End Sub

    Private Function SumFolderSize(sDirectory As String, includeSub As Boolean, mindisplay As Long) As Double
        Dim curfoldersumsize As Long = 0
        ' local files
        Dim curFolderFilelist As String() = Directory.GetFiles(sDirectory)
        For Each file1 As String In curFolderFilelist
            Dim curfilesize = FileSystem.FileLen(file1)
            curfoldersumsize += curfilesize
            'Dim sMsg2 As String = String.Format("Size of {0} is {1}. ", file1, displayFilesizeK(curfilesize))
            'Console.WriteLine(sMsg2)
        Next

        ' subfolders
        If includeSub Then
            Dim curFolderSubfolderList = Directory.GetDirectories(sDirectory)
            For Each subfolder1 As String In curFolderSubfolderList
                If Not IsSubfolderInaccessibleForSize(subfolder1) Then
                    Dim sub1size = SumFolderSize(subfolder1, includeSub, mindisplay)
                    curfoldersumsize += sub1size
                End If
            Next
        End If

        'display
        If curfoldersumsize >= mindisplay Then
            Dim sMsg As String = String.Format("Total size of {0} is {1}. ", sDirectory, displayFilesizeK(curfoldersumsize))
            Console.WriteLine(sMsg)
        End If

        Return curfoldersumsize
    End Function

    Private Function displayFilesize(filesize As Long) As String
        ' filesize (Long) is in bytes
        If filesize < 0 Then
            Return "ErrorSize"
        End If
        If filesize < 1000 Then
            Dim ret As String = String.Format("{0} Bytes", filesize)
            Return ret
        End If
        If filesize < 1000000 Then
            Dim numKb As Double = filesize / 1000.0
            Dim ret As String = String.Format("{0:0.00} KB", numKb)
            Return ret
        End If
        If filesize < 1000000000 Then
            Dim numMb As Double = filesize / 1000000.0
            Dim ret As String = String.Format("{0:0.00} MB", numMb)
            Return ret
        End If
        If filesize >= 1000000000 Then
            Dim numGb As Double = filesize / 1000000000.0
            Dim ret As String = String.Format("{0:0.00} GB", numGb)
            Return ret
        End If
    End Function

    Private Function displayFilesizeK(filesize As Long) As String
        ' filesize (Long) is in bytes
        If filesize < 0 Then
            Return "ErrorSize"
        End If
        If filesize < 1024 Then
            Dim ret As String = String.Format("{0} Bytes", filesize)
            Return ret
        End If
        If filesize < (1024 * 1024) Then
            Dim numKb As Double = filesize / 1024.0
            Dim ret As String = String.Format("{0:0.00} KB", numKb)
            Return ret
        End If
        If filesize < (1024 * 1024 * 1024) Then
            Dim numMb As Double = filesize / (1024.0 * 1024.0)
            Dim ret As String = String.Format("{0:0.00} MB", numMb)
            Return ret
        End If
        If filesize >= (1024 * 1024 * 1024) Then
            Dim numGb As Double = filesize / (1024.0 * 1024.0 * 1024.0)
            Dim ret As String = String.Format("{0:0.00} GB", numGb)
            Return ret
        End If
    End Function

    Private Function IsSubfolderInaccessibleForSize(subfolder1 As String) As Boolean
        Try
            Dim x = File.GetAccessControl(subfolder1)
        Catch ex As Exception
            'Console.WriteLine($"Access failed for {subfolder1}.")
            Return True ' skip if it's a system folder
        End Try
        ' check if you actually have access
        Try
            Dim y = Directory.EnumerateFiles(subfolder1)
        Catch ex As Exception
            'Console.WriteLine($"Enumerate failed for {subfolder1}.")
            Return True ' skip if it's a system folder
        End Try
        ' check skip list
        ' these things throw exceptions when i try to access them
        Dim listskiplist = New List(Of String)
        listskiplist.Add("EBWebView\Default")
        listskiplist.Add("UAdABhAGkAbABzAA")
        listskiplist.Add("cff98207-7059-4440-aa9d-580bd8557786_ADAL")
        listskiplist.Add("servicing\LCU\Package_for_RollupFix~31bf3856ad364e35~amd64~~19041.5011.1.13\amd64_microsoft-windows-a..g-whatsnew.appxmain_31bf3856ad364e35_10.0.19041.4355_none_ee89351905ec7ddf\f")
        listskiplist.Add("Package_for_RollupFix")
        For Each entry1 In listskiplist
            If subfolder1.Contains(entry1) Then
                'Console.WriteLine($"SkipList for {subfolder1}.")
                Return True ' skip if it's on the list
            End If
        Next


        Return False
    End Function
#End Region

#Region "RemnantSimulation"
    Private Sub RemnantSimulation()
        Console.WriteLine("starting Remnant Simulation...")
        Console.WriteLine(DateTime.Now)
        Console.WriteLine("Importing Sheet Use Data...")
        Dim tableSheetUsage As DataTable = ImportSheetUseData()
        Const numruns As Integer = 5 ' how many runs are you going to do through each combo, to then be averaged
        Dim listSheetUsages As List(Of DataTable) = GenerateListSheetUsages(tableSheetUsage, numruns)
        Dim listsheetusageint As List(Of DataTable) = GenerateListSheetUsagesInt(listSheetUsages)
        Console.WriteLine("Creating Remnant Size Table...")
        Dim remnantsizetable As DataTable = CreateRemnantSizeTable()
        Console.WriteLine("Clearing Output Table...")
        countWriteLine = 0
        Console.WriteLine(DateTime.Now)
        Console.WriteLine("Running Remnant Simulations...")
        For Each row1 As DataRow In remnantsizetable.Rows
            ' we are going to run the simulation multiple times with randomized data
            ' and store each temp result as an object() in a list. 
            ' to be combined after completing all of the runs. taking the median. 
            Dim ComboData As List(Of Object()) = New List(Of Object())
            'Dim cursheetuseorder As DataTable = tableSheetUsage
            For i As Integer = 0 To numruns - 1
                ' run the simulation on the current order
                RunRemnantSimulation(listSheetUsages(i), row1, listsheetusageint(i))
                ' Package row
                Dim values As Object() = {
                    countWriteLine, gk1l, gk1w, gk2l, gk2w, gk3l, gk3w, gk4l, gk4w,
                    fullsheetsused, gcounts(1), gcounts(2), gcounts(3), gcounts(4),
                    maxremsstored(1), maxremsstored(2), maxremsstored(3), maxremsstored(4),
                    actualremsused(1), actualremsused(2), actualremsused(3), actualremsused(4),
                    idealremsused(1), idealremsused(2), idealremsused(3), idealremsused(4)
                }
                ' add the result row to the list
                ComboData.Add(values)
                ' randomize the order for the next sim
                'cursheetuseorder = RandomizeRows(tableSheetUsage, i)
            Next
            ' combine results
            Dim combo_repr_values As Object() = GetReprValues(ComboData, "mean")


            ' TODO: collect and output data
            WriteLineToExcel(combo_repr_values)
        Next

        Console.WriteLine(DateTime.Now)
        Dim pause As Integer = 0
    End Sub

    ''' <summary>
    ''' 
    ''' </summary>
    ''' <returns></returns>
    Private Function GenerateListSheetUsages(tableSheetUsage As DataTable, numruns As Integer) As List(Of DataTable)
        Dim ret As List(Of DataTable) = New List(Of DataTable)
        Dim cur As DataTable = tableSheetUsage
        For i As Integer = 0 To numruns - 1
            ret.Add(cur)
            cur = RandomizeRows(tableSheetUsage, i)
        Next
        Return ret
    End Function

    Private Function GenerateListSheetUsagesInt(listSheetUsages As List(Of DataTable)) As List(Of DataTable)
        Dim ret As List(Of DataTable) = New List(Of DataTable)
        For Each tablesheetusage In listSheetUsages
            Dim tablexusedyusedint As DataTable = CreateXusedYusedIntTable(tablesheetusage)
            ret.Add(tablexusedyusedint)
        Next
        Return ret

    End Function

    Private Function GetReprValues(ComboData As List(Of Object()), repr_by As String) As Object()
        Dim result(ComboData(0).Length - 1) As Object
        For i As Integer = 0 To ComboData(0).Length - 1
            Dim values As New List(Of Decimal)
            For Each row As Object() In ComboData
                values.Add(CDec(row(i)))
            Next
            Select Case repr_by.ToLower()
                Case "median"
                    values.Sort()
                    Dim middle As Integer = values.Count \ 2
                    If values.Count Mod 2 = 0 Then
                        result(i) = (values(middle - 1) + values(middle)) / 2D
                    Else
                        result(i) = values(middle)
                    End If
                Case "mean"
                    Dim total As Decimal = 0D
                    For Each value As Decimal In values
                        total += value
                    Next
                    result(i) = total / values.Count
                Case Else
                    Throw New ArgumentException("repr_by must be ""median"" or ""mean"".")
            End Select
        Next
        Return result
    End Function


    ' constants
    Dim fsl As Decimal = 120.0 ' full sheet length
    Dim fsw As Decimal = 60.0 ' full sheet width
    Dim buffer As Decimal = 0.5 ' assignment buffer

    ' globals
    ' remnant sizes
    Dim gk1w As Decimal
    Dim gk1l As Decimal
    Dim gk2w As Decimal
    Dim gk2l As Decimal
    Dim gk3w As Decimal
    Dim gk3l As Decimal
    Dim gk4w As Decimal
    Dim gk4l As Decimal
    Dim gRemSizesList As List(Of Integer)

    ' remnant counts
    Dim gk1c As Integer
    Dim gk2c As Integer
    Dim gk3c As Integer
    Dim gk4c As Integer
    Dim gcounts As List(Of Integer) ' 

    ' order smallest to largest
    Dim orderrems As Integer()

    ' counts
    Dim fullsheetsused As Integer
    Dim idealremsused As List(Of Integer)
    Dim actualremsused As List(Of Integer)
    Dim maxremsstored As List(Of Integer)

    ''' <summary>
    ''' this function takes the remnant sizes and simulates a 2 year sample of what would happen with the sheets and remnants
    ''' </summary>
    ''' <param name="tableSheetUsage"></param>
    ''' <param name="remnantsizes"></param>
    ''' <returns></returns>
    Private Function RunRemnantSimulation(tableSheetUsage As DataTable, remnantsizes As DataRow, tablexusedyusedint As DataTable)
        ' set the remnant sizes
        gk1w = remnantsizes(0)
        gk1l = remnantsizes(1)
        gk2w = remnantsizes(2)
        gk2l = remnantsizes(3)
        gk3w = remnantsizes(4)
        gk3l = remnantsizes(5)
        gk4w = remnantsizes(6)
        gk4l = remnantsizes(7)
        gRemSizesList = New List(Of Integer)
        gRemSizesList.Add(gk1w)
        gRemSizesList.Add(gk1l)
        gRemSizesList.Add(gk2w)
        gRemSizesList.Add(gk2l)
        gRemSizesList.Add(gk3w)
        gRemSizesList.Add(gk3l)
        gRemSizesList.Add(gk4w)
        gRemSizesList.Add(gk4l)

        ' set the remnant counts to 0 at the start of the sim
        gk1c = 0
        gk2c = 0
        gk3c = 0
        gk4c = 0
        gcounts = New List(Of Integer)
        gcounts.Add(-1) ' empty
        gcounts.Add(0) ' k1
        gcounts.Add(0) ' k2
        gcounts.Add(0) ' k3
        gcounts.Add(0) ' k4

        fullsheetsused = 0
        idealremsused = New List(Of Integer)({-1, 0, 0, 0, 0})
        actualremsused = New List(Of Integer)({-1, 0, 0, 0, 0})
        maxremsstored = New List(Of Integer)({-1, 0, 0, 0, 0})

        ' order the remnants from smallest to largest
        Dim k1area As Decimal = gk1w * gk1l
        Dim k2area As Decimal = gk2w * gk2l
        Dim k3area As Decimal = gk3w * gk3l
        Dim k4area As Decimal = gk4w * gk4l
        orderrems = SortIndices2(k1area, k2area, k3area, k4area, gk1l, gk2l, gk3l, gk4l)

        ' generate the table of xused/yused that is ceilinged to integer, strictly for checking for remnant creation
        'Dim tablexusedyusedint As DataTable = CreateXusedYusedIntTable(tableSheetUsage)

        For i As Integer = 0 To tableSheetUsage.Rows.Count - 1
            Dim isheetxused As Integer = tablexusedyusedint.Rows(i)!isheetxused
            Dim isheetyused As Integer = tablexusedyusedint.Rows(i)!isheetyused
            Dim thisrow As DataRow = tableSheetUsage.Rows(i)
            SimulateSheetRun(thisrow, isheetxused, isheetyused)
        Next


        'For Each sheetuse As DataRow In tableSheetUsage.Rows
        '    SimulateSheetRun(sheetuse)
        'Next



    End Function

    Private Function CreateXusedYusedIntTable(tableSheetUsage As DataTable) As DataTable
        Dim result As DataTable = New DataTable

        result.Columns.Add("isheetxused", GetType(Integer))
        result.Columns.Add("isheetyused", GetType(Integer))

        For Each row As DataRow In tableSheetUsage.Rows

            Dim x As Integer = CInt(Math.Ceiling(CDec(row("SheetXUsed"))))
            Dim y As Integer = CInt(Math.Ceiling(CDec(row("SheetYUsed"))))

            result.Rows.Add(x, y)

        Next

        Return result

    End Function

    Public Function SortIndices(k1a As Decimal, k2a As Decimal, k3a As Decimal, k4a As Decimal) As Integer()

        Dim values() As Decimal = {k1a, k2a, k3a, k4a}
        Dim indices() As Integer = {1, 2, 3, 4}

        Array.Sort(values, indices)

        Return indices

    End Function

    ''' <summary>
    ''' this function takes in an a value and a b value for each remnant.
    ''' the a value is area
    ''' the b value is length (x axis)
    ''' this sorts the remnants smallest to largest, by area, with the tiebreaker being the remnant that is shortest in the x axis. 
    ''' this is used to determine which usage to prioritize, and the flip is which creation to prioritize. 
    ''' </summary>
    ''' <param name="k1a"></param>
    ''' <param name="k2a"></param>
    ''' <param name="k3a"></param>
    ''' <param name="k4a"></param>
    ''' <param name="k1b"></param>
    ''' <param name="k2b"></param>
    ''' <param name="k3b"></param>
    ''' <param name="k4b"></param>
    ''' <returns></returns>
    Public Function SortIndices2(k1a As Decimal, k2a As Decimal, k3a As Decimal, k4a As Decimal, k1b As Decimal, k2b As Decimal, k3b As Decimal, k4b As Decimal) As Integer()

        Dim a() As Decimal = {k1a, k2a, k3a, k4a}
        Dim b() As Decimal = {k1b, k2b, k3b, k4b}
        Dim indices() As Integer = {1, 2, 3, 4}

        Array.Sort(indices, Function(x, y)
                                Dim result As Integer = a(x - 1).CompareTo(a(y - 1))

                                If result = 0 Then
                                    result = b(x - 1).CompareTo(b(y - 1))
                                End If

                                Return result
                            End Function)

        Return indices

    End Function

    Private Function SimulateSheetRun(sheetuse As DataRow, isheetxused As Integer, isheetyused As Integer)
        Dim xused As Decimal = sheetuse(5)
        Dim yused As Decimal = sheetuse(6)
        Dim ixused As Integer = isheetxused
        Dim iyused As Integer = isheetyused

        ' set sheet size and sheet size rem
        Dim sheetx As Decimal = fsl
        Dim sheety As Decimal = fsw

        ' check for sheet use
        ' check for ideal sheet use
        ' check for k1, then k4, then k2, then k3
        ' check first option
        Dim idealchoice As Integer = -1 ' what is the ideal remnant usage choice if all remnant bins are not empty
        Dim actualchoice As Integer = -1 ' what is the best remnant it could choose based on current stock
        For Each remchoice As Integer In orderrems
            Dim widththisrem As Decimal = gRemSizesList((remchoice - 1) * 2)
            Dim lengththisrem As Decimal = gRemSizesList((remchoice - 1) * 2 + 1)
            ' check if the batch can fit on this first remnant
            Dim canfit As Boolean = CanFitUsage(xused, yused, widththisrem, lengththisrem, buffer)
            If canfit Then
                If idealchoice = -1 Then
                    idealchoice = remchoice
                    idealremsused(idealchoice) = idealremsused(idealchoice) + 1
                End If
                If gcounts(remchoice) > 0 Then
                    'choose this for simulation
                    actualchoice = remchoice
                    actualremsused(actualchoice) = actualremsused(actualchoice) + 1
                    gcounts(remchoice) = gcounts(remchoice) - 1
                    sheetx = lengththisrem
                    sheety = widththisrem
                    Exit For ' stop checking if youve found an actual match
                End If
            End If
        Next
        If actualchoice = -1 Then
            fullsheetsused = fullsheetsused + 1
        End If


        ' now check for creation
        Dim cursheetxrem As Integer = sheetx
        Dim cursheetyrem As Integer = sheety
        ' start with the biggest remnants
        For i As Integer = orderrems.Length - 1 To 0 Step -1
            Dim remchoice As Integer = orderrems(i)
            ' Dim widththisrem As Decimal = gRemSizesList((remchoice - 1) * 2)
            ' Dim iwidththisrem As Integer = CInt(widththisrem)
            Dim iwidththisrem As Integer = gRemSizesList((remchoice - 1) * 2)
            ' Dim lengththisrem As Decimal = gRemSizesList((remchoice - 1) * 2 + 1)
            ' Dim ilengththisrem As Integer = CInt(lengththisrem)
            Dim ilengththisrem As Integer = gRemSizesList((remchoice - 1) * 2 + 1)
            ' for this remnant, start at x120 and work your way back. see if you can create any remnants off the end of the sheetusedx
            Dim xspace As Integer = cursheetxrem - ixused
            Dim numremsx As Integer = xspace \ ilengththisrem ' integer division
            Dim numremsy As Integer = cursheetyrem \ iwidththisrem ' integer division
            Dim numremscreated = numremsx * numremsy
            If numremscreated > 0 Then
                ' create the remnants
                gcounts(remchoice) = gcounts(remchoice) + numremscreated
                cursheetxrem = cursheetxrem - ilengththisrem * numremsx
                ' update maxes
                If gcounts(remchoice) > maxremsstored(remchoice) Then
                    maxremsstored(remchoice) = gcounts(remchoice)
                End If
            End If
            ' next, see if there is space to create this remnant along the y48 axis
            Dim yspace As Integer = cursheetyrem - iyused
            Dim numremsy2 As Integer = yspace \ iwidththisrem ' integer division
            Dim numremsx2 As Integer = cursheetxrem \ ilengththisrem ' integer division
            Dim numremscreated2 = numremsx2 * numremsy2
            If numremscreated2 > 0 Then
                ' create the remnants
                gcounts(remchoice) = gcounts(remchoice) + numremscreated2
                cursheetyrem = cursheetyrem - iwidththisrem * numremsy2
                ' update maxes
                If gcounts(remchoice) > maxremsstored(remchoice) Then
                    maxremsstored(remchoice) = gcounts(remchoice)
                End If
            End If

            ' check sideways remnant creation w/ largest remnant
            Const sidewayscreationon = True
            If sidewayscreationon Then
                ' start at x120 and work your way back
                Dim xspace3 As Integer = cursheetxrem - ixused
                Dim numremsx3 As Integer = xspace3 \ iwidththisrem ' integer division
                Dim numremsy3 As Integer = cursheetyrem \ ilengththisrem ' integer division
                Dim numremscreated3 = numremsx3 * numremsy3
                If numremscreated3 > 0 Then
                    ' create the remnants
                    gcounts(remchoice) = gcounts(remchoice) + numremscreated3
                    cursheetxrem = cursheetxrem - iwidththisrem * numremsx3
                    ' update maxes
                    If gcounts(remchoice) > maxremsstored(remchoice) Then
                        maxremsstored(remchoice) = gcounts(remchoice)
                    End If
                End If
                ' next, see if there is space to create this remnant along the y48 axis
                Dim yspace4 As Integer = cursheetyrem - iyused
                Dim numremsy4 As Integer = yspace4 \ ilengththisrem ' integer division
                Dim numremsx4 As Integer = cursheetxrem \ iwidththisrem ' integer division
                Dim numremscreated4 = numremsx4 * numremsy4
                If numremscreated4 > 0 Then
                    ' create the remnants
                    gcounts(remchoice) = gcounts(remchoice) + numremscreated4
                    cursheetyrem = cursheetyrem - ilengththisrem * numremsy4
                    ' update maxes
                    If gcounts(remchoice) > maxremsstored(remchoice) Then
                        maxremsstored(remchoice) = gcounts(remchoice)
                    End If
                End If
            End If


        Next




    End Function

    ''' <summary>
    ''' decides whether the current batch can fit on a remnant
    ''' </summary>
    ''' <param name="xused"></param>
    ''' <param name="yused"></param>
    ''' <param name="widthrem"></param>
    ''' <param name="lengthrem"></param>
    ''' <param name="buffer"></param>
    ''' <returns></returns>
    Private Function CanFitUsage(xused As Decimal, yused As Decimal, widthrem As Decimal, lengthrem As Decimal, buffer As Decimal) As Boolean
        If lengthrem = fsl Then ' if it is a whole length remnant
            Dim ret = True ' for this axis
        Else
            If xused + buffer > lengthrem Then
                Return False
            End If
        End If

        If widthrem = fsw Then ' if it is a full width remnant
            Dim ret = True ' for this axis
        Else
            If yused + buffer > widthrem Then
                Return False
            End If
        End If

        Return True
    End Function

    Private Sub WriteLineToExcel()

        Dim fullfilepath As String = "C:\Users\cbaumgartner\Documents\remnant_sim_results.csv"

        If countWriteLine = 0 Then
            writeResultHeader(fullfilepath)
        End If

        ' Package row
        Dim values As Object() = {
            countWriteLine, gk1l, gk1w, gk2l, gk2w, gk3l, gk3w, gk4l, gk4w,
            fullsheetsused, gcounts(1), gcounts(2), gcounts(3), gcounts(4),
            maxremsstored(1), maxremsstored(2), maxremsstored(3), maxremsstored(4),
            actualremsused(1), actualremsused(2), actualremsused(3), actualremsused(4),
            idealremsused(1), idealremsused(2), idealremsused(3), idealremsused(4)
        }
        AppendRow(fullfilepath, values)
        countWriteLine = countWriteLine + 1
    End Sub

    Private Sub WriteLineToExcel(values As Object())

        Dim fullfilepath As String = "C:\Users\cbaumgartner\Documents\remnant_sim_results.csv"

        If countWriteLine = 0 Then
            writeResultHeader(fullfilepath)
        End If

        AppendRow(fullfilepath, values)
        countWriteLine = countWriteLine + 1
    End Sub

    Dim countWriteLine As Integer

    Private Sub writeResultHeader(fullfilepath As String)
        ' check if there are results there
        If File.Exists(fullfilepath) Then
            File.Delete(fullfilepath)
        End If
        Using writer As New StreamWriter(fullfilepath, True)
            writer.Write("CountWriteLine")
            writer.Write(",")
            writer.Write("K1L")
            writer.Write(",")
            writer.Write("K1W")
            writer.Write(",")
            writer.Write("K2L")
            writer.Write(",")
            writer.Write("K2W")
            writer.Write(",")
            writer.Write("K3L")
            writer.Write(",")
            writer.Write("K3W")
            writer.Write(",")
            writer.Write("K4L")
            writer.Write(",")
            writer.Write("K4W")
            writer.Write(",")
            writer.Write("Num Fullsheets Used")
            writer.Write(",")
            writer.Write("End Inv K1")
            writer.Write(",")
            writer.Write("End Inv K2")
            writer.Write(",")
            writer.Write("End Inv K3")
            writer.Write(",")
            writer.Write("End Inv K4")
            writer.Write(",")
            writer.Write("Max Inv K1")
            writer.Write(",")
            writer.Write("Max Inv K2")
            writer.Write(",")
            writer.Write("Max Inv K3")
            writer.Write(",")
            writer.Write("Max Inv K4")
            writer.Write(",")
            writer.Write("Actual Used K1")
            writer.Write(",")
            writer.Write("Actual Used K2")
            writer.Write(",")
            writer.Write("Actual Used K3")
            writer.Write(",")
            writer.Write("Actual Used K4")
            writer.Write(",")
            writer.Write("Ideal Used K1")
            writer.Write(",")
            writer.Write("Ideal Used K2")
            writer.Write(",")
            writer.Write("Ideal Used K3")
            writer.Write(",")
            writer.Write("Ideal Used K4")

            writer.WriteLine()
        End Using
    End Sub

    ''' <summary>
    ''' actually write (append) the line of values to the csv output
    ''' </summary>
    ''' <param name="filePath"></param>
    ''' <param name="values"></param>
    Public Sub AppendRow(filePath As String, values() As Object)
        Using writer As New StreamWriter(filePath, True)
            For i As Integer = 0 To values.Length - 1
                If i > 0 Then
                    writer.Write(",")
                End If
                writer.Write(values(i).ToString())
            Next
            writer.WriteLine()
        End Using
    End Sub

    Private Function ImportSheetUseData() As DataTable
        Dim data1 As DataTable = ImportExcelData("C:\Users\cbaumgartner\documents\sheetusage0370blksmt.csv")
        Return data1
    End Function

    Private Function CreateRemnantSizeTable() As DataTable
        ' columns
        ' k1W - k1L - k2W - k2L - k3W - k3L - k4W - k4L
        Dim table As New DataTable()
        table.Columns.Add("K1Width", GetType(Decimal))
        table.Columns.Add("K1Length", GetType(Decimal))
        table.Columns.Add("K2Width", GetType(Decimal))
        table.Columns.Add("K2Length", GetType(Decimal))
        table.Columns.Add("K3Width", GetType(Decimal))
        table.Columns.Add("K3Length", GetType(Decimal))
        table.Columns.Add("K4Width", GetType(Decimal))
        table.Columns.Add("K4Length", GetType(Decimal))

        ' set specs
        ' k3 is always 120x24
        ' k2 and k4 are always 48 wide
        ' k1 is always 24 wide
        ' k1, k2, k4 length are every combination of integers from 1 to 119

        ' Generate every combination of k1L, k2L, and k4L
        For k1L As Integer = 30 To 50
            For k1w As Integer = 60 To 60
                For k2L As Integer = 50 To 73
                    For k3w As Integer = 14 To 30 Step 2
                        For k4L As Integer = 60 To 100

                            Dim row As DataRow = table.NewRow()

                            row("K1Width") = k1w
                            row("K1Length") = k1L

                            row("K2Width") = 60
                            row("K2Length") = k2L

                            row("K3Width") = k3w
                            row("K3Length") = 120

                            row("K4Width") = 60
                            row("K4Length") = k4L

                            table.Rows.Add(row)

                        Next
                    Next
                Next
            Next

        Next
        Return table

        'For k1L As Integer = 1 To 119
        '    For k2L As Integer = 1 To 119
        '        For k4L As Integer = 1 To 119
    End Function

    Public Function ImportExcelData(filePath As String) As DataTable

        Dim table As New DataTable()

        table.Columns.Add("BatchNumber", GetType(Integer))
        table.Columns.Add("Material", GetType(String))
        table.Columns.Add("Thickness", GetType(Integer))
        table.Columns.Add("Plant", GetType(Integer))
        table.Columns.Add("SheetNumber", GetType(Integer))
        table.Columns.Add("SheetXUsed", GetType(Decimal))
        table.Columns.Add("SheetYUsed", GetType(Decimal))

        Using reader As New StreamReader(filePath)

            ' Skip header row
            reader.ReadLine()

            While Not reader.EndOfStream

                Dim line As String = reader.ReadLine()
                Dim values() As String = line.Split(","c)

                Dim row As DataRow = table.NewRow()

                row("BatchNumber") = Integer.Parse(values(0))
                row("Material") = values(1)
                row("Thickness") = Integer.Parse(values(2))
                row("Plant") = Integer.Parse(values(3))
                row("SheetNumber") = Integer.Parse(values(4))
                row("SheetXUsed") = Decimal.Parse(values(5))
                row("SheetYUsed") = Decimal.Parse(values(6))

                table.Rows.Add(row)

            End While

        End Using

        Return table

    End Function

    Private Function RandomizeSheetOrder(table1 As DataTable)
        Const seed1 As Integer = 12345
        Dim table2 As DataTable = RandomizeRows(table1, seed1)
        Return table2
    End Function

    Public Function RandomizeRows(table As DataTable, seed As Integer) As DataTable

        Dim random As New Random(seed)
        Dim shuffled As DataTable = table.Clone()

        Dim rows As New List(Of DataRow)(table.Rows.Cast(Of DataRow)())

        ' Fisher-Yates shuffle
        For i As Integer = rows.Count - 1 To 1 Step -1
            Dim j As Integer = random.Next(i + 1)

            Dim temp As DataRow = rows(i)
            rows(i) = rows(j)
            rows(j) = temp
        Next

        ' Add rows in randomized order
        For Each row As DataRow In rows
            shuffled.ImportRow(row)
        Next

        Return shuffled

    End Function
#End Region

#Region "DivisionSpeedTest"
    Private Sub DivisionSpeedTest()
        Dim dividend As Decimal = 36.789
        Dim cursheetxrem As Decimal = dividend
        Dim numiter As Integer = 100000000

        Console.WriteLine("Junk")
        Console.WriteLine(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"))
        For i As Integer = 1 To numiter
            Dim val1 = CInt(Math.Floor(cursheetxrem)) \ i
        Next
        Console.WriteLine(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"))


        Console.WriteLine("Floor")
        Console.WriteLine(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"))
        For i As Integer = 1 To numiter
            Dim val1 = CInt(Math.Floor(cursheetxrem)) \ i
        Next
        Console.WriteLine(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"))

        Console.WriteLine("Truncate")
        Console.WriteLine(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"))
        For i As Integer = 1 To numiter
            Dim val1 = CInt(Math.Truncate(cursheetxrem)) \ i
        Next
        Console.WriteLine(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"))

        Console.WriteLine("Truncate Long double")
        Console.WriteLine(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"))
        For i As Integer = 1 To numiter
            Dim id As Double = i
            Dim val1 = CInt(Math.Truncate(cursheetxrem)) \ id
        Next
        Console.WriteLine(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"))

        Console.WriteLine("Truncate Long double cint")
        Console.WriteLine(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"))
        For i As Integer = 1 To numiter
            Dim id As Double = i
            Dim val1 = CInt(Math.Truncate(cursheetxrem)) \ CInt(id)
        Next
        Console.WriteLine(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"))

        Console.WriteLine("Integer Division")
        Console.WriteLine(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"))
        For i As Integer = 1 To numiter
            Dim val1 = cursheetxrem \ i
        Next
        Console.WriteLine(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"))

        Console.WriteLine("Dec Div Plus Math Truncate")
        Console.WriteLine(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"))
        For i As Integer = 1 To numiter
            Dim val1 = CInt(Math.Truncate(cursheetxrem / CDec(i)))
        Next
        Console.WriteLine(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"))

        Console.WriteLine("Dec Div Plus Math Truncate to integer")
        Console.WriteLine(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"))
        For i As Integer = 1 To numiter
            Dim val1 As Integer = CInt(Math.Truncate(cursheetxrem / CDec(i)))
        Next
        Console.WriteLine(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"))


    End Sub
#End Region




#Region "Commented out code"
    ' all the code that i couldnt compile because of missing references. will delete later probably.

    '#Region "Gather Stored Procedures"
    '    Private Sub GatherStoredProcedures()
    '        Dim listservers As List(Of DBFinder.Server) = GetListOfDBServers()
    '        ' update 03-19-26: remove UPFNASQL as we cannot connect to that one
    '        listservers.RemoveAt(1)
    '        Dim bWorks As Boolean = testSomeConnections(listservers)
    '        If Not bWorks Then
    '            Exit Sub
    '        End If
    '        For Each serv In listservers
    '            Using theConnection As New SqlConnection(serv.connectionString)
    '                theConnection.Open()
    '                getDBList(serv)
    '                theConnection.Close()
    '            End Using
    '        Next
    '        For Each serv In listservers
    '            For Each db In serv.databaselist
    '                getSPList(db, serv)
    '            Next
    '        Next
    '        Dim path As String = "C:\UPF\mtUPF\"
    '        Dim foldername As String = "StoredProcedures"
    '        If Directory.Exists(path + foldername) Then
    '            Directory.Delete(path + foldername, True)
    '        End If
    '        Directory.CreateDirectory(path + foldername)
    '        For Each serv In listservers
    '            Dim fname1 As String = String.Format("{0}{1}\{2}", path, foldername, serv.shortname)
    '            Directory.CreateDirectory(fname1)
    '            For Each db In serv.databaselist
    '                Dim fname2 As String = String.Format("{0}\{1}", fname1, db.dbname)
    '                Directory.CreateDirectory(fname2)
    '                For Each sp As StoredProcedure In db.splist
    '                    Dim fname3 As String = String.Format("{0}\{1}.sql", fname2, sp.spname)
    '                    File.AppendAllText(fname3, sp.text)
    '                Next
    '            Next
    '        Next
    '    End Sub

    '    Private Function GetListOfDBServers() As List(Of DBFinder.Server)
    '        Dim listServers = New List(Of DBFinder.Server)
    '        'listServers.Add(New Server("UPFSQL1", My.Settings.connTT, New Windows.Forms.CheckBox))
    '        'listServers.Add(New Server("UPFSQL2", My.Settings.connCAM, New Windows.Forms.CheckBox))
    '        listServers.Add(New Server("UPFSQL1A", SQL_Functions1.TankTrakConnectionString, New Windows.Forms.CheckBox))
    '        listServers.Add(New Server("UPFNASQL", My.Settings.connUPFNA, New Windows.Forms.CheckBox))
    '        listServers.Add(New Server("UPFNASIGMA1\SIGMANEST", My.Settings.connSigma, New Windows.Forms.CheckBox))
    '        listServers.Add(New Server("UPFACUSQL", My.Settings.connAcu, New Windows.Forms.CheckBox))
    '        Return listServers
    '    End Function

    '    Private Sub getSPList(db As Database, serv As Server)
    '        Dim sBuild As StringBuilder = New StringBuilder("")
    '        sBuild.AppendFormat("Use [{0}] ", db.dbname)
    '        sBuild.AppendFormat(vbCrLf)
    '        sBuild.AppendFormat("select o.name, o.object_id, s.text ")
    '        sBuild.AppendFormat(vbCrLf)
    '        sBuild.AppendFormat("from sys.objects o ")
    '        sBuild.AppendFormat(vbCrLf)
    '        sBuild.AppendFormat("inner join syscomments s on s.id = o.object_id ")
    '        sBuild.AppendFormat(vbCrLf)
    '        sBuild.AppendFormat("where [type] = 'P' order by name ")
    '        Dim sSql As String = sBuild.ToString()
    '        Dim result1 As DataTable = anonQuery(serv.connectionString, sSql)
    '        db.splist = New List(Of StoredProcedure)
    '        For Each row1 As DataRow In result1.Rows
    '            Dim cur As StoredProcedure = New StoredProcedure
    '            cur.spname = row1!name
    '            cur.spschema = "dbo"
    '            cur.sp_object_id = row1!object_id
    '            cur.text = row1!text
    '            db.splist.Add(cur)
    '        Next
    '    End Sub

    '    Private Sub getDBList(serv As Server)
    '        'create the list of databases if it doesn't already exist
    '        If serv.databaselist Is Nothing Then
    '            serv.databaselist = New List(Of Database)
    '        Else
    '            Exit Sub
    '        End If
    '        Dim sSql As String
    '        sSql = String.Format("select name from sys.databases")
    '        Dim dt1 = anonQuery(serv.connectionString, sSql)
    '        If dt1.Rows.Count Then
    '            For Each r In dt1.Rows
    '                If Not Server.systemDBs.Contains(r!name) Then
    '                    serv.databaselist.Add(New Database(r!name))
    '                End If
    '            Next
    '        End If
    '    End Sub

    '    Private Function testSomeConnections(listConn As List(Of Server)) As Boolean
    '        Dim ret As Boolean = True
    '        For Each server In listConn
    '            ret = ret And testConnection(server)
    '        Next
    '        Return ret
    '    End Function

    '    Private Function testConnection(server As Server) As Boolean
    '        Try
    '            Dim sSql As String
    '            sSql = "select name, database_id, create_date from sys.databases"
    '            Dim dt1 = anonQuery(server.connectionString, sSql)
    '            If dt1.Rows.Count = 0 Then
    '                Throw New Exception("no databases found")
    '            End If
    '            LogToScreen("Connection to " & server.shortname & " is working.")
    '            server.connStatus = True
    '        Catch ex As Exception
    '            LogToScreen("Connection to " & server.shortname & " failed. Error: " & ex.Message)
    '            server.connStatus = False
    '            server.cb.Checked = False
    '            server.cb.Enabled = False
    '        End Try

    '        Return server.connStatus
    '    End Function

    '    Private Function anonQuery(ByRef theConn As String, ByRef theQuery As String) As DataTable
    '        Dim result As New DataTable
    '        Using theConnection As New SqlConnection(theConn)
    '            theConnection.Open()
    '            result = makeQuery(theConnection, theQuery)
    '            theConnection.Close()
    '        End Using
    '        Return result
    '    End Function

    '    Private Function makeQuery(ByRef theConnection As SqlConnection, ByRef theQuery As String) As DataTable
    '        Dim result As New DataTable
    '        Using cmd As New SqlCommand(theQuery, theConnection)
    '            cmd.CommandType = CommandType.Text
    '            Using dataAdaptor As New SqlDataAdapter(cmd)
    '                dataAdaptor.Fill(result)
    '            End Using
    '        End Using
    '        Return result
    '    End Function

    '    Private Function anonNonquery(ByRef theConn As String, ByRef theQuery As String) As Integer
    '        Dim rows As New Integer
    '        Using theConnection As New SqlConnection(theConn)
    '            theConnection.Open()
    '            Using cmd As New SqlCommand(theQuery, theConnection)
    '                cmd.CommandType = CommandType.Text
    '                rows = cmd.ExecuteNonQuery()
    '            End Using
    '            theConnection.Close()
    '        End Using
    '        Return rows
    '    End Function

    '    Private Sub LogToScreen(ByVal sMsg As String)
    '        Dim text = String.Format("{0}: - {1}", Now.ToString("MM/dd/yyyy HH:mm:ss"), sMsg)
    '        Console.WriteLine(text)
    '    End Sub


    '#End Region

    '#Region "TransferFlushPegDefects"
    '    Private Sub TransferFlushPegDefects()
    '        ' get the ones i need to change
    '        Dim sSql1 As String = "
    'select td.*, tfi.date
    'from tbldefects td
    'left join tblTempFinal_Inspect tfi on tfi.JobNo = td.jobno
    'where date > '2024-01-01'
    'and DefectID = 51
    'and defectqty > 0
    '"
    '        Dim result1 As DataTable = SQL_Functions1.anonQuery(SQL_Functions1.TankTrakConnectionString, sSql1)
    '        ' go through each one
    '        For Each row1 As DataRow In result1.Rows
    '            Dim jobno = row1!JobNo
    '            'get the db id, total of each job
    '            Dim sSql2 As String = "
    'select * 
    'from tblDefects
    'where jobno = '{0}'
    'and defectid in (51, 50)
    'order by defectid
    '"
    '            sSql2 = String.Format(sSql2, jobno)
    '            Dim result2 As DataTable = SQL_Functions1.anonQuery(SQL_Functions1.TankTrakConnectionString, sSql2)
    '            Dim num50 As Integer = result2.Rows(0)!DefectQty
    '            Dim num51 As Integer = result2.Rows(1)!DefectQty
    '            Dim sum1 As Integer = num50 + num51
    '            If num50 > 0 And num51 > 0 Then
    '                Dim pauseee = 0
    '            End If
    '            ' update the num50 to the new total
    '            Dim sSql3 As String = "
    'update tbldefects
    'set defectqty = {0}
    'where jobno = '{1}'
    'and defectid = 50
    '"
    '            sSql3 = String.Format(sSql3, sum1, jobno)

    '            ' update the num51 to 0
    '            Dim sSql4 As String = "
    'update tbldefects
    'set defectqty = 0
    'where jobno = '{1}'
    'and defectid = 51
    '"
    '            sSql4 = String.Format(sSql4, sum1, jobno)
    '            Dim rows As Integer = SQL_Functions1.anonNonquery(SQL_Functions1.TankTrakConnectionString, sSql3)
    '            Dim rows2 As Integer = SQL_Functions1.anonNonquery(SQL_Functions1.TankTrakConnectionString, sSql4)
    '            Dim pause = 1
    '        Next
    '    End Sub
    '#End Region

    '#Region "add barcode to acu field service"
    '    Private Sub AddBarcodeToAcuOld()
    '        ' get the items that need it
    '        Dim sSql As String = "
    'select refnbr, serialnumber, *
    'from [AcumaticaDB].[dbo].[FSEquipment]
    'where companyid = 3
    'and Barcode is null
    'and serialnumber in
    '(
    '	select jobnbr
    '	from acumaticadb.dbo.upfviewacujobs vaj
    '	where shipdate > '2018-01-01' and ordertype = 'so'
    ')
    '"
    '        Dim result1 As DataTable = SQL_Functions1.anonQuery(SQL_Functions1.AcumaticaDBConnectionString, sSql)
    '        ' process each item that needs info
    '        For Each row1 As DataRow In result1.Rows
    '            Dim sSql2 As String = "
    'select jobnbr, sitecd
    'from upfacusql.acumaticadb.dbo.upfviewacujobs vaj
    'where ordertype = 'so'
    'and status ='C'
    'and jobnbr = '{0}'
    '"
    '            sSql2 = String.Format(sSql2, row1!serialnumber)
    '            Dim result2 As DataTable = SQL_Functions1.anonQuery(SQL_Functions1.AcumaticaDBConnectionString, sSql2)
    '            If result2.Rows.Count <> 1 Then
    '                ' not an acu tank
    '                Continue For
    '            End If
    '            ' get the sitecd
    '            Dim sitecdraw = result2.Rows(0)!sitecd
    '            Dim sitecd As String = sitecdraw.ToString().Trim()
    '            ' put it in the acu equipment
    '            Dim sSql3 As String = "
    'update [AcumaticaDB].[dbo].[FSEquipment]
    'set barcode = '{0}'
    'where companyid = 3
    'and refnbr = '{1}'
    '"
    '            sSql3 = String.Format(sSql3, sitecd, row1!refnbr)
    '            Dim rows As Integer = SQL_Functions1.anonNonquery(SQL_Functions1.AcumaticaDBConnectionString, sSql3)
    '            Dim pause = 1
    '        Next

    '    End Sub

    '    Private Function AddBarcodeToAcu() As Boolean
    '        Dim didstuff As Boolean = False
    '        ' get the items that need it
    '        Dim sSql As String = "
    'select fse.refnbr, fse.serialnumber, vaj.sitecd
    'from [AcumaticaDB].[dbo].[FSEquipment] fse
    'left join acumaticadb.dbo.upfviewacujobs vaj on vaj.jobnbr = fse.serialnumber
    'where ordertype = 'so'
    'and shipdate > '2018-01-01'
    'and companyid = 3
    'and barcode is null
    '"
    '        Dim result1 As DataTable = SQL_Functions1.anonQuery(SQL_Functions1.AcumaticaDBConnectionString, sSql)
    '        ' set up the lists
    '        Dim list10 As List(Of String) = New List(Of String)
    '        Dim list20 As List(Of String) = New List(Of String)
    '        Dim list30 As List(Of String) = New List(Of String)
    '        ' process each item that needs info, into a list
    '        For Each row1 As DataRow In result1.Rows
    '            Dim refnbr As String = row1!refnbr
    '            Dim serialnumber As String = row1!serialnumber
    '            Dim sitecd As String = row1!sitecd
    '            sitecd = sitecd.Trim()
    '            If sitecd = "10" Then
    '                list10.Add(refnbr)
    '            End If
    '            If sitecd = "20" Then
    '                list20.Add(refnbr)
    '            End If
    '            If sitecd = "30" Then
    '                list30.Add(refnbr)
    '            End If
    '        Next
    '        'apply the lists
    '        ' put it in the acu equipment
    '        '10
    '        If list10.Count > 0 And list10.Count < 1000 Then
    '            Dim sbuild As StringBuilder = New StringBuilder("")
    '            sbuild.Append("(")
    '            For i As Integer = 0 To list10.Count - 2
    '                Dim ref As String = list10(i)
    '                sbuild.AppendFormat("'{0}', ", ref)
    '            Next
    '            sbuild.AppendFormat("'{0}') ", list10(list10.Count - 1))
    '            Dim ssql2 As String = sbuild.ToString
    '            Dim sSql3 As String = "
    'update [AcumaticaDB].[dbo].[FSEquipment]
    'set barcode = '{0}'
    'where companyid = 3
    'and refnbr in {1}
    '"
    '            sSql3 = String.Format(sSql3, 10, ssql2)
    '            Dim rows As Integer = SQL_Functions1.anonNonquery(SQL_Functions1.AcumaticaDBConnectionString, sSql3)
    '            Dim pause = 1
    '            didstuff = True
    '        End If
    '        '20
    '        If list20.Count > 0 And list20.Count < 1000 Then
    '            Dim sbuild As StringBuilder = New StringBuilder("")
    '            sbuild.Append("(")
    '            For i As Integer = 0 To list20.Count - 2
    '                Dim ref As String = list20(i)
    '                sbuild.AppendFormat("'{0}', ", ref)
    '            Next
    '            sbuild.AppendFormat("'{0}') ", list20(list20.Count - 1))
    '            Dim ssql2 As String = sbuild.ToString
    '            Dim sSql3 As String = "
    'update [AcumaticaDB].[dbo].[FSEquipment]
    'set barcode = '{0}'
    'where companyid = 3
    'and refnbr in {1}
    '"
    '            sSql3 = String.Format(sSql3, 20, ssql2)
    '            Dim rows As Integer = SQL_Functions1.anonNonquery(SQL_Functions1.AcumaticaDBConnectionString, sSql3)
    '            Dim pause = 1
    '            didstuff = True
    '        End If
    '        ' if list20 > 1000, then do separate lists
    '        If list20.Count >= 1000 Then
    '            Dim sbuild As StringBuilder = New StringBuilder("")
    '            sbuild.Append("(")
    '            For i As Integer = 0 To 998
    '                Dim ref As String = list20(i)
    '                sbuild.AppendFormat("'{0}', ", ref)
    '            Next
    '            sbuild.AppendFormat("'{0}') ", list20(999))
    '            Dim ssql2 As String = sbuild.ToString
    '            Dim sSql3 As String = "
    'update [AcumaticaDB].[dbo].[FSEquipment]
    'set barcode = '{0}'
    'where companyid = 3
    'and refnbr in {1}
    '"
    '            sSql3 = String.Format(sSql3, 20, ssql2)
    '            Dim rows As Integer = SQL_Functions1.anonNonquery(SQL_Functions1.AcumaticaDBConnectionString, sSql3)
    '            Dim pause = 1
    '            didstuff = True
    '        End If
    '        '30
    '        If list30.Count > 0 And list30.Count < 1000 Then
    '            Dim sbuild As StringBuilder = New StringBuilder("")
    '            sbuild.Append("(")
    '            For i As Integer = 0 To list30.Count - 2
    '                Dim ref As String = list30(i)
    '                sbuild.AppendFormat("'{0}', ", ref)
    '            Next
    '            sbuild.AppendFormat("'{0}') ", list30(list30.Count - 1))
    '            Dim ssql2 As String = sbuild.ToString
    '            Dim sSql3 As String = "
    'update [AcumaticaDB].[dbo].[FSEquipment]
    'set barcode = '{0}'
    'where companyid = 3
    'and refnbr in {1}
    '"
    '            sSql3 = String.Format(sSql3, 30, ssql2)
    '            Dim rows As Integer = SQL_Functions1.anonNonquery(SQL_Functions1.AcumaticaDBConnectionString, sSql3)
    '            Dim pause = 1
    '            didstuff = True
    '        End If
    '        ' if list30 > 1000, then do separate lists
    '        If list30.Count >= 1000 Then
    '            Dim sbuild As StringBuilder = New StringBuilder("")
    '            sbuild.Append("(")
    '            For i As Integer = 0 To 998
    '                Dim ref As String = list30(i)
    '                sbuild.AppendFormat("'{0}', ", ref)
    '            Next
    '            sbuild.AppendFormat("'{0}') ", list30(999))
    '            Dim ssql2 As String = sbuild.ToString
    '            Dim sSql3 As String = "
    'update [AcumaticaDB].[dbo].[FSEquipment]
    'set barcode = '{0}'
    'where companyid = 3
    'and refnbr in {1}
    '"
    '            sSql3 = String.Format(sSql3, 30, ssql2)
    '            Dim rows As Integer = SQL_Functions1.anonNonquery(SQL_Functions1.AcumaticaDBConnectionString, sSql3)
    '            Dim pause = 1
    '            didstuff = True
    '        End If
    '        Return didstuff
    '    End Function

    '    Private Sub doallacubarcode()
    '        Dim go As Boolean = True
    '        While (go)
    '            go = AddBarcodeToAcu()
    '        End While
    '    End Sub
    '#End Region

    '#Region "get laser spreadsheet points"
    '    ''' <summary>
    '    ''' this function takes the data from a row in tbllogthermwoods and puts the points into a spreadsheet csv
    '    ''' </summary>
    '    Private Sub GetLaserSpreadsheetPoints()
    '        Dim outfile As String = "C:\Users\cbaumgartner\Documents\profilepointsfromdb.csv"
    '        Dim dbid As Integer = 171093
    '        Dim sSql As String = "
    'select info2
    'from tbllogthermwoods
    'where id = {0}
    '"
    '        sSql = String.Format(sSql, dbid)
    '        Dim result1 As DataTable = SQL_Functions1.anonQuery(SQL_Functions1.CAMministratorConnectionString, sSql)
    '        If result1.Rows.Count = 0 Then
    '            MsgBox("no rows")
    '            Exit Sub
    '        End If
    '        Dim raw = result1.Rows(0)!info2
    '        If IsDBNull(raw) Then
    '            MsgBox("null")
    '            Exit Sub
    '        End If
    '        Dim values As String = raw
    '        File.WriteAllText(outfile, values)
    '    End Sub
    '#End Region

    '#Region "removeremnantsfromoldbatchings"
    '    Private Sub ResetRemnants()
    '        Dim hd As DataTable = gethelpingdata()
    '        Dim batches As List(Of Integer) = GetListOfBatchesFromQARows(hd)
    '        Dim numchanged = setAllocated_RemnantsOfTheseBatches(batches)
    '    End Sub

    '    Private Function gethelpingdata() As DataTable
    '        Dim ssql As String = "
    'select helpingdata
    'from [TankTrak].[dbo].[tblQueueAuto]  as a 
    'where a.logtimestamp < (select max(logtimestamp) from [TankTrak].[dbo].[tblQueueAuto] as c where c.jobnbr = a.jobnbr 
    '--and c.[status] = 'Cut'
    ') 
    'and [status] = 'sent2printpackman' 
    'and logtimestamp > '2024-01-01'
    'order by jobnbr
    '"
    '        Dim result1 As DataTable = SQL_Functions1.anonQuery(SQL_Functions1.TankTrakConnectionString, ssql)
    '        Return result1
    '    End Function

    '    Private Function setAllocated_RemnantsOfTheseBatches(batches As List(Of Integer)) As Integer
    '        Dim ssql = "
    'update tblRemnantLibrary
    'set status = 'cut'
    'where status = 'allocated'
    'and plant = 30
    'and batchuse in ({0})
    '"
    '        Dim sbuild = New StringBuilder("")
    '        For i As Integer = 0 To batches.Count - 2
    '            sbuild.AppendFormat("'{0}', ", batches(i))
    '        Next
    '        sbuild.AppendFormat("'{0}'", batches(batches.Count - 1))
    '        Dim batchuse = sbuild.ToString()
    '        ssql = String.Format(ssql, batchuse)

    '        Return 0
    '    End Function
    '#End Region

    '    ''' <summary>
    '    ''' in this method, specify a query that returns info2 columns from the database. 
    '    ''' this method then gets that data and puts it into profilepoints_x.csv files.
    '    ''' </summary>
    '    Private Sub PutLaserDataInProfilePointFiles()
    '        Dim sSql As String = "
    'select * 
    'from upfsql2.camministrator.dbo.tbllogthermwoods
    'where appname like '%calib%'
    'and logtimestamp > '2024-04-24'
    'and info2 is not null
    'order by logthermwood, logtimestamp
    '"
    '        Dim result1 As DataTable = SQL_Functions1.anonQuery(SQL_Functions1.TankTrakConnectionString, sSql)
    '        For i As Integer = 0 To result1.Rows.Count - 1
    '            Dim row1 As DataRow = result1.Rows(i)
    '            Dim text As String = row1!Info2
    '            Dim filename = String.Format("C:\Users\cbaumgartner\Documents\profilepoints_{0}.csv", i)
    '            File.WriteAllText(filename, text)
    '        Next
    '    End Sub



    'Private Sub createFloridaABSet()
    '    Using conn As New SqlConnection(My.Settings.connTT)
    '        conn.Open()
    '        Dim sSql As String = "select parttypeid, batchname from tblautobatch_setdetail where setid = 4"
    '        Dim result As New DataTable
    '        Using cmd As New SqlCommand(sSql, conn)
    '            cmd.CommandType = CommandType.Text
    '            Using dataAdaptor As New SqlDataAdapter(cmd)
    '                dataAdaptor.Fill(result)
    '            End Using
    '        End Using
    '        For Each r As DataRow In result.Rows
    '            sSql = String.Format("insert into [tblAutoBatch_SetDetail] (setid, parttypeid, batchname, logtimestamp, loguserid, logterminal) values (8, {0}, '{1}', '2023-05-04 10:37:42.203', 4616, 'UPFSQL1')", r!parttypeid, r!batchname)
    '            Dim rows As Integer
    '            Using cmd As New SqlCommand(sSql, conn)
    '                cmd.CommandType = CommandType.Text
    '                rows = cmd.ExecuteNonQuery()
    '            End Using
    '        Next
    '    End Using
    'End Sub

    '#Region "acuBasePrice"

    '    Private Sub transferAcumaticaPriceDataToBasePrice()
    '        ' get the stuff
    '        Using conn As New SqlConnection(My.Settings.connAcu)
    '            conn.Open()
    '            Dim sSql As String = ""
    '            Dim sSqlBuild As StringBuilder = New StringBuilder("select pricetype, a.inventoryid, a.curyid, uom, effectivedate, expirationdate, salesprice, ")
    '            sSqlBuild.Append("i.inventorycd, descr, i.baseprice as iBasePrice, c.BasePrice as cBasePrice ")
    '            sSqlBuild.Append(vbCrLf)
    '            sSqlBuild.Append("from ARSalesPrice a ")
    '            sSqlBuild.Append(vbCrLf)
    '            sSqlBuild.Append("left join inventoryitem i on a.inventoryid = i.inventoryid and a.companyid = i.companyid ")
    '            sSqlBuild.Append(vbCrLf)
    '            sSqlBuild.Append("left join InventoryItemCurySettings c on a.inventoryid = c.inventoryid and a.companyid = c.companyid ")
    '            sSqlBuild.Append(vbCrLf)
    '            sSqlBuild.Append("where a.companyid = 3 and pricetype = 'B' and expirationdate is null ")
    '            sSqlBuild.Append(vbCrLf)
    '            sSqlBuild.Append("order by inventorycd")
    '            sSql = sSqlBuild.ToString
    '            Dim result As New DataTable
    '            Using cmd As New SqlCommand(sSql, conn)
    '                cmd.CommandType = CommandType.Text
    '                Using dataAdaptor As New SqlDataAdapter(cmd)
    '                    dataAdaptor.Fill(result)
    '                End Using
    '            End Using
    '            ' what stuff do we need to update?
    '            'ARPriceWorksheetDetail CurrentPrice - no, this is just a worksheet
    '            'SOLine (6 columns) - no, this is past or current tanks. dont change these orders
    '            'InventoryItemCurySettings BasePrice - yes, this changes the price in item -> Price/Cost
    '            'ARTran (5 columns) - no, this is former transactions, dont change this
    '            'SOShipLine UnitPrice - no, this is past/current shipping info
    '            'InventoryItem BasePrice - yes, this is the base inventory price - what we want to change. unclear what uses this vs using 
    '            'curysettings base price. i think it is duplicate info. change them both

    '            'PLAN: you have grabbed all the base price inventory id's and salesprices
    '            '0. print the settings to a file so we know what we changed
    '            '1. go into inventoryitemcurysettings and change baseprice to salesprice^
    '            '2. go into inventoryitem and change baseprice to salesprice^
    '            '3. go into arsalesprice and set expirationdate = yesterday, may 8. this should disable the price increase. not
    '            '   that it matters because the base price should now equal the increased price
    '            '4. go into arpriceworksheet and set expirationdate = yesterday for 000001 to 000024 (not the tidemans)
    '            Dim count = 0
    '            Dim filepath = "C:\Users\cbaumgartner\Documents\"
    '            Dim filename = "transferAcumaticaPriceDataToBasePrice.txt"
    '            Dim wholefile = String.Format("{0}{1}", filepath, filename)
    '            writeHeader(wholefile)
    '            For Each r As DataRow In result.Rows
    '                count += 1
    '                writePriceData(wholefile, r)
    '                '1. 
    '                sSqlBuild = New StringBuilder("update inventoryitemcurysettings")
    '                sSqlBuild.Append(vbCrLf)
    '                sSqlBuild.AppendFormat("set baseprice = {0} where inventoryid = {1} and companyid = 3", r!salesprice, r!inventoryid)
    '                sSql = sSqlBuild.ToString
    '                Dim rows As Integer
    '                Using cmd As New SqlCommand(sSql, conn)
    '                    cmd.CommandType = CommandType.Text
    '                    rows = cmd.ExecuteNonQuery()
    '                End Using
    '                If rows <> 1 Then
    '                    Console.WriteLine(String.Format("update IICS for Iid {0}, Icd {1} updated {2} rows. ", r!inventoryid, r!inventorycd, rows))
    '                    Console.ReadLine()
    '                End If
    '                '2. 
    '                sSqlBuild = New StringBuilder("update inventoryitem")
    '                sSqlBuild.Append(vbCrLf)
    '                sSqlBuild.AppendFormat("set baseprice = {0} where inventoryid = {1} and companyid = 3", r!salesprice, r!inventoryid)
    '                sSql = sSqlBuild.ToString
    '                Using cmd As New SqlCommand(sSql, conn)
    '                    cmd.CommandType = CommandType.Text
    '                    rows = cmd.ExecuteNonQuery()
    '                End Using
    '                If rows <> 1 Then
    '                    Console.WriteLine(String.Format("update IItem for Iid {0}, Icd {1} updated {2} rows. ", r!inventoryid, r!inventorycd, rows))
    '                    Console.ReadLine()
    '                End If
    '                '3. 
    '                sSqlBuild = New StringBuilder("update arsalesprice")
    '                sSqlBuild.Append(vbCrLf)
    '                sSqlBuild.AppendFormat("set expirationdate = '2023-05-08' where inventoryid = {0} and companyid = 3 and pricetype = 'B' ", r!inventoryid)
    '                sSql = sSqlBuild.ToString
    '                Using cmd As New SqlCommand(sSql, conn)
    '                    cmd.CommandType = CommandType.Text
    '                    rows = cmd.ExecuteNonQuery()
    '                End Using
    '                If rows <> 1 Then
    '                    Console.WriteLine(String.Format("update ARSP exp date for Iid {0}, Icd {1} updated {2} rows. ", r!inventoryid, r!inventorycd, rows))
    '                    Console.ReadLine()
    '                End If
    '            Next
    '        End Using
    '    End Sub

    '    Sub SpacedWrite(Filename As String, Text As String, Space As Int16)
    '        Dim Spacelength = Space - Text.Length
    '        My.Computer.FileSystem.WriteAllText(Filename, Text, True)
    '        For i As Int16 = 1 To Spacelength
    '            My.Computer.FileSystem.WriteAllText(Filename, " ", True)
    '        Next
    '    End Sub

    '    Sub writePriceData(filename As String, r As DataRow)
    '        SpacedWrite(filename, r!inventoryid, 12)
    '        SpacedWrite(filename, r!salesprice, 18)
    '        SpacedWrite(filename, r!curyid, 8)
    '        SpacedWrite(filename, r!uom, 6)
    '        SpacedWrite(filename, r!inventorycd, 14)
    '        Dim strDescr As String = r!descr
    '        If strDescr.Length > 23 Then
    '            strDescr = strDescr.Substring(0, 23)
    '        End If
    '        SpacedWrite(filename, strDescr, 25)
    '        SpacedWrite(filename, r!iBasePrice, 18)
    '        SpacedWrite(filename, r!cBasePrice, 18)
    '        My.Computer.FileSystem.WriteAllText(filename, vbCrLf, True)
    '    End Sub

    '    Sub writeHeader(filename As String)
    '        My.Computer.FileSystem.WriteAllText(filename, "", False)
    '        SpacedWrite(filename, "InventoryID", 12)
    '        SpacedWrite(filename, "SalesPrice", 18)
    '        SpacedWrite(filename, "CuryID", 8)
    '        SpacedWrite(filename, "UOM", 6)
    '        SpacedWrite(filename, "InventoryCD", 14)
    '        SpacedWrite(filename, "Description", 25)
    '        SpacedWrite(filename, "iBasePrice", 18)
    '        SpacedWrite(filename, "cBasePrice", 18)
    '        My.Computer.FileSystem.WriteAllText(filename, vbCrLf, True)
    '    End Sub

    '#End Region

    '#Region "acu inventory status"
    '    Private Sub setStatusToDesired()
    '        countEachCategory()
    '        Dim dictClasses As Dictionary(Of Integer, String) = getitemClasses()
    '        setStatus(dictClasses)
    '    End Sub

    '    Private Function setStatus(dictClasses As Dictionary(Of Integer, String))
    '        Using conn As New SqlConnection(My.Settings.connAcu)
    '            conn.Open()
    '            Dim sSql As String = ""
    '            Dim sSqlBuild As StringBuilder = New StringBuilder("")
    '            For Each itemclass In dictClasses
    '                sSqlBuild = New StringBuilder("")
    '                sSqlBuild.Append("update InventoryItem ")
    '                sSqlBuild.Append(vbCrLf)
    '                sSqlBuild.Append("set itemstatus = '{0}' ")
    '                sSqlBuild.Append(vbCrLf)
    '                sSqlBuild.Append("where companyid = 3 and DeletedDatabaseRecord = 0 and Itemstatus = 'AC' ")
    '                sSqlBuild.Append(vbCrLf)
    '                sSqlBuild.Append("and itemclassid = {1} ")
    '                sSql = String.Format(sSqlBuild.ToString, itemclass.Value, itemclass.Key)
    '                Dim rows As Integer
    '                Using cmd As New SqlCommand(sSql, conn)
    '                    cmd.CommandType = CommandType.Text
    '                    rows = cmd.ExecuteNonQuery()
    '                End Using
    '                Console.WriteLine(String.Format("{0} itemstatus values set to {1} where classid = {2}", rows, itemclass.Value, itemclass.Key))
    '            Next

    '        End Using
    '    End Function

    '    Private Function getitemClasses() As Dictionary(Of Integer, String) ' dictionary (itemclassid, string to set "NS"/"NP")
    '        Using conn As New SqlConnection(My.Settings.connAcu)
    '            conn.Open()
    '            Dim sSql As String = ""
    '            Dim sSqlBuild As StringBuilder = New StringBuilder("select itemclassid, itemclasscd, descr ")
    '            sSqlBuild.Append(vbCrLf)
    '            sSqlBuild.Append("from INItemClass ")
    '            sSqlBuild.Append(vbCrLf)
    '            sSqlBuild.Append("where companyid = 3 and DeletedDatabaseRecord = 0 order by itemclasscd")
    '            sSql = sSqlBuild.ToString
    '            Dim result As New DataTable
    '            Using cmd As New SqlCommand(sSql, conn)
    '                cmd.CommandType = CommandType.Text
    '                Using dataAdaptor As New SqlDataAdapter(cmd)
    '                    dataAdaptor.Fill(result)
    '                End Using
    '            End Using
    '            Dim dict As Dictionary(Of Integer, String) = New Dictionary(Of Integer, String)
    '            For Each row In result.Rows
    '                dict.Add(row!itemclassid, getStatus(row!itemclasscd))
    '            Next
    '            Return dict
    '        End Using

    '    End Function

    '    Private Function getStatus(itemclasscd As String) As String
    '        ' NS means no sales which means it is a purchasing part that we buy
    '        ' NP means no purchasing which means it is a sales part that we sell
    '        Dim first As String = itemclasscd.Substring(0, 1)
    '        If ("12345".Contains(first)) Then
    '            Return "NS"
    '        End If
    '        If ("669;783;820;820N;900;999".Contains(itemclasscd)) Then
    '            Return "NS"
    '        End If
    '        Return "NP"
    '    End Function

    '    Private Class prefixRange
    '        Public startprefix As Integer
    '        Public endprefix As Integer
    '        Public setstatus As String

    '        Sub New(sp As Integer, ep As Integer, ss As String)
    '            startprefix = sp
    '            endprefix = ep
    '            setstatus = ss
    '        End Sub
    '    End Class

    '    Private Sub countEachCategory()
    '        ' get the stuff
    '        Using conn As New SqlConnection(My.Settings.connAcu)
    '            conn.Open()
    '            Dim sSql As String = ""
    '            Dim sSqlBuild As StringBuilder = New StringBuilder("select * ")
    '            sSqlBuild.Append(vbCrLf)
    '            sSqlBuild.Append("from InventoryItem a ")
    '            sSqlBuild.Append(vbCrLf)
    '            sSqlBuild.Append("where a.companyid = 3 and DeletedDatabaseRecord = 0 and stkitem = {0} and Itemstatus = 'AC' ")
    '            sSqlBuild.Append(vbCrLf)
    '            sSqlBuild.Append("order by stkitem, inventorycd")
    '            sSql = sSqlBuild.ToString
    '            Dim sSqlNonstockActive = String.Format(sSql, "0")
    '            Dim sSqlStockActive = String.Format(sSql, "1")
    '            Dim result As New DataTable
    '            Dim result2 As New DataTable
    '            Using cmd As New SqlCommand(sSqlNonstockActive, conn)
    '                cmd.CommandType = CommandType.Text
    '                Using dataAdaptor As New SqlDataAdapter(cmd)
    '                    dataAdaptor.Fill(result)
    '                End Using
    '            End Using
    '            Dim numNonstockActive = result.Rows.Count
    '            Using cmd As New SqlCommand(sSqlStockActive, conn)
    '                cmd.CommandType = CommandType.Text
    '                Using dataAdaptor As New SqlDataAdapter(cmd)
    '                    dataAdaptor.Fill(result2)
    '                End Using
    '            End Using
    '            Dim numStockActive = result2.Rows.Count
    '            Console.WriteLine(String.Format("{0} rows found in NonStock, {1} rows found in Stock", numNonstockActive, numStockActive))

    '        End Using
    '    End Sub

    '#End Region

    '#Region "Remnants Insert Unused"
    '    Private Sub InsertRemnantsUnused()
    '        Dim start1 As Integer = 0
    '        Dim end1 As Integer = 26 * 26 * 26 - 1
    '        Dim digits = 3
    '        Dim alphabetlength = 26
    '        Dim totalrows = 0
    '        For i As Integer = start1 To end1
    '            Dim sIDstring = ConvertToString(i, digits, alphabetlength)
    '            Dim sBuild As StringBuilder = New StringBuilder("")
    '            sBuild.AppendLine("insert into [TankTrak].[dbo].[tblRemnantLibrary] ")
    '            sBuild.AppendLine("(IDstring, status, logtimestamp) ")
    '            sBuild.AppendFormat("values ('{0}', 'unused', CURRENT_TIMESTAMP) ", sIDstring)
    '            Dim sSql = sBuild.ToString
    '            Dim rows = anonNonquery(My.Settings.connTT, sSql)
    '            totalrows += rows
    '        Next
    '        Console.WriteLine("Total rows inserted: " & totalrows)
    '    End Sub

    '    Private Function ConvertToString(num As Integer, digits As Integer, alphabetlength As Integer) As String
    '        Dim ret As String = ""
    '        Dim firstdivisor As Integer = Math.Pow(alphabetlength, digits - 1)
    '        For i As Integer = 0 To digits - 1
    '            Dim quotient = num \ firstdivisor
    '            Dim ascii As Byte = System.Text.Encoding.ASCII.GetBytes("A")(0) + quotient
    '            Dim asciiarray As Byte() = {ascii}
    '            Dim letter As String = System.Text.Encoding.ASCII.GetString(asciiarray)
    '            ret = ret & letter
    '            num = num Mod firstdivisor
    '            firstdivisor = firstdivisor / alphabetlength
    '        Next
    '        Return ret
    '    End Function
    '#End Region

    '#Region "Acumatica Insert HSO from Saleslogix"
    '    ''' <summary>
    '    ''' Call this function to import ticket data from saleslogix into acumatica workflow test. 
    '    ''' delete all hso records before running this (delete FROM [AcumaticaDB].[dbo].[FSServiceOrder] where SrvOrdType = 'HSO'), (delete from acumaticadb.dbo.FSSODet where SrvOrdType = 'HSO' ).
    '    ''' </summary>
    '    Private Sub AcumaticaInsertHSOFromSaleslogix()
    '        ClearFSSOAndFSSODet()
    '        Dim Ticket_Data As DataTable = GetRawTicketDataFromSaleslogix()
    '        Dim listSsql As List(Of String) = PrepHSOInsertQueries(Ticket_Data)
    '        Dim success As Boolean = ExecuteImportIntoAcuHSO(listSsql)
    '    End Sub

    '    Private Sub ClearFSSOAndFSSODet()
    '        Dim connstr As String = My.Settings.connAcu
    '        Dim ssql As String = "
    'delete 
    'from FSSODet 
    'where companyid = 5 and srvordtype = 'HSO' 
    '--and refnbr >= '001-00090000'
    '"
    '        Dim rows1 As Integer = anonNonquery(connstr, ssql)
    '        ssql = "
    'delete 
    'from FSServiceOrder 
    'where srvordtype = 'hso' and companyid = 5 
    '--and refnbr >= '001-00-090000'
    '"
    '        Dim rows2 As Integer = anonNonquery(connstr, ssql)
    '    End Sub

    '    Private Function GenerateGUID() As String
    '        Dim id As String = Guid.NewGuid().ToString("N")
    '        id = id.Insert(20, "-")
    '        id = id.Insert(16, "-")
    '        id = id.Insert(12, "-")
    '        id = id.Insert(8, "-")
    '        Return id
    '    End Function

    '    ''' <summary>
    '    ''' gets all the data needed for the inserts
    '    ''' </summary>
    '    ''' <returns> a data table containing every all the data needed for inserts</returns>
    '    Private Function GetRawTicketDataFromSaleslogix() As DataTable
    '        Dim sSql As String = "
    '  select 
    '  --top 20
    '  -- all the display columns
    '  t.alternatekeyprefix + '-' + t.alternatekeysuffix as ticketid1, 
    '  isnull(t.assigneddate, t.receiveddate) as date1, 
    '  t.Issue, 
    '  t.C_ServiceType, 
    '  t.area, 
    '  t.category, 
    '  t.subject, 
    '  t.notes, 
    '    -- now all the joined display fields (saleslogix)
    '  parea.text as tankarea, 
    '  pfeat.text as tankfeatures,
    '  prob.notes as description, 
    '  sol.notes as resolution, 
    '  a.account, 
    '  -- now all the joined display fields (acumatica)
    '  e.customerid, 
    '  e.customerlocationid, 
    '  e.SMEquipmentID, 
    '  (select top 1 CBID from  upfacusql.acumaticadb.dbo.fscustomerbillingsetup s where s.customerid = e.customerid and s.companyid = 5) as CBID, 
    '  (select top 1 addressid from upfacusql.acumaticadb.dbo.FSAddress fsa where fsa.baccountid = e.customerid and fsa.companyid = 5 order by addressid) as addressid, 
    '  -- now all the join columns
    '  t.accountproductid, 
    '  t.accountid, 
    '  t.c_tankarea, 
    '  t.c_tankfeatures, 
    '  t.ticketid, 
    '  c.SERIAL

    '  from [UPFNASQL].[SALESLOGIX].[sysdba].ticket t
    '  -- join all the regular saleslogix tables
    '  left join [UPFNASQL].[SALESLOGIX].[sysdba].picklist parea on parea.itemid = t.C_tankarea
    '  left join [UPFNASQL].[SALESLOGIX].[sysdba].picklist pfeat on pfeat.itemid = t.C_tankfeatures
    '  left join [UPFNASQL].[SALESLOGIX].[sysdba].ticketproblem prob on prob.ticketid = t.ticketid
    '  left join [UPFNASQL].[SALESLOGIX].[sysdba].ticketsolution sol on sol.ticketid = t.ticketid
    '  left join [UPFNASQL].[SALESLOGIX].[sysdba].account a on t.accountid = a.accountid
    '  left join [UPFNASQL].[SALESLOGIX].[sysdba].c_equipment c on t.accountproductid = c.C_EquipmentID
    '  -- now join the equipment to the equipment i already put in acumatica
    '  left join upfacusql.acumaticadb.dbo.fsequipment e on e.SerialNumber = c.SERIAL and e.companyid = 5
    '  --left join upfacusql.acumaticadb.dbo.fscustomerbillingsetup s on s.customerid = e.customerid and s.companyid = 5
    '  --left join upfacusql.acumaticadb.dbo.FSAddress fsa on fsa.baccountid = e.customerid and fsa.companyid = 5

    '  -- prevent returning duplicate rows
    '  where 1=1
    '   --and ((fsa.addressid <= (select min(fsa2.addressid) from upfacusql.acumaticadb.dbo.FSAddress fsa2 where fsa2.baccountid = fsa.baccountid and fsa2.companyid = 5)) or fsa.addressid is null)

    '  -- display average results
    '  --and t.alternatekeysuffix >= '090000'
    '  order by ticketid1 
    '"
    '        Dim sconn As String = My.Settings.connTT
    '        Dim result1 As DataTable = anonQuery(sconn, sSql)
    '        Return result1
    '    End Function

    '    ''' <summary>
    '    ''' creates all the insert queries needed to insert
    '    ''' </summary>
    '    ''' <param name="Ticket_Data">the Ticket Data</param>
    '    ''' <returns>a list of query strings, including FSServiceOrder, FSSODet, and Note</returns>
    '    Private Function PrepHSOInsertQueries(Ticket_Data As DataTable) As List(Of String)
    '        ' get setup data
    '        Dim SOID As Integer = GetStartingSOID()
    '        Dim listRefNbr As List(Of String) = New List(Of String)()


    '        'do the large numbers things, taking the data in sections
    '        Const maxinserts As Integer = 200
    '        Dim numinserts As Integer = Ticket_Data.Rows.Count
    '        Dim numqueries As Integer = numinserts \ maxinserts + 1 ' integer division
    '        Dim ret As List(Of String) = New List(Of String)
    '        For k As Integer = 0 To numqueries - 1
    '            ' decide size of inner loop
    '            Dim innerloopsize As Integer
    '            If k = numqueries - 1 Then ' this is the last inner loop
    '                innerloopsize = numinserts Mod maxinserts
    '            Else
    '                innerloopsize = maxinserts
    '            End If

    '            Dim counter As Integer = 0 ' for the replacestrings in FSSODet

    '            ' write sql statement headers
    '            Dim sSqlServiceOrderHeader As String = "
    'insert into [AcumaticaDB].[dbo].[FSServiceOrder]
    '  (RefNbr, CustomerID, BillCustomerID, LocationID, BillLocationID, CBID, ServiceOrderAddressID, ServiceOrderContactID, CutOffDate, OrderDate, DocDesc, -- stuff that changes for each ticket
    '  LineCntr, MaxLineNbr, ScheduledServiceCount, ServiceCount, NoteID, --stuff that is related to note/line items
    '  CompanyID, SrvOrdType, BAccountRequired, BillingBy, BranchID, BranchLocationID, CuryID, CuryInfoID, Priority, SalesPersonID, severity, SourceType, status, TaxCalcMode, TaxZoneID, WorkflowTypeID, CreatedByID, CreatedByScreenID, CreatedDateTime, LastModifiedByID, LastModifiedByScreenID, LastModifiedDateTime, --stuff that is constant for all tickets
    '  PendingAPARSOPost, opendoc, AllowInvoice, AllowOverrideContactAddress, APBillLineCntr, ApptDurationTotal, AppointmentsNeeded, ApptOrderTotal, ApptNeededLineCntr, BillableOrderTotal, BillOnlyCompletedClosed, Commissionable, CompleteServiceCount, CostTotal, CuryApptOrderTotal, CuryBillableOrderTotal, CuryCostTotal, CuryDiscTot, CuryDocTotal, CuryEstimatedOrderTotal, CuryTaxTotal, CuryVatExemptTotal, CuryVatTaxableTotal, DiscTot, DocTotal, EstimatedDurationTotal, EstimatedOrderTotal, IsTaxValid, PendingINPost, PendingPOLineCntr, ProjectID, Quote, SplitLineCntr, Hold, Billed, Awaiting, Completed, Closed, Canceled, Copied, Confirmed, TaxTotal, VatExemptTotal, VatTaxableTotal, WaitingForParts) --stuff that is 0 for all tickets
    'output INSERTED.SOID 
    'values 
    '"
    '            Dim sSqlFSSODetheader As String = "
    '  insert into [AcumaticaDB].[dbo].[FSSODet]
    '  (RefNbr, BillCustomerID, ShipDate, TranDate, InventoryID, SMEquipmentID, TranDesc, 
    '  SOID, 
    '  CompanyID, SrvOrdType, AcctID, BillingRule, BranchID, CuryInfoID, DocumentDiscountRate, EquipmentAction, GroupDiscountRate, InvtMult, IsFree, LineNbr, LineRef, LineType, ManualDisc, Operation, ShipComplete, SiteID, SiteLocationID, Status, SortOrder, SubID, SubItemID, TaxCategoryID, UOM, Warranty, CreatedByID, CreatedByScreenID, CreatedDateTime, LastModifiedByID, LastModifiedByScreenID, LastModifiedDateTime, NoteID, 
    '  ApptCntr, ApptDuration, ApptEstimatedDuration, ApptQty, ApptTranAmt, BaseBillableQty, BaseEstimatedQty, BaseOpenQty, BaseShippedQty, BillableExtPrice, BillableQty, BillableTranAmt, ContractRelated, Completed, CoveredQty, CuryApptTranAmt, CuryBillableExtPrice, CuryBillableTranAmt, CuryDiscAmt, CuryEstimatedTranAmt, CuryExtCost, CuryExtraUsageUnitPrice, CuryUnitCost, CuryUnitPrice, DiscAmt, DiscPct, EstimatedDuration, EstimatedQty, EstimatedTranAmt, ExtCost, ExtraUsageQty, ExtraUsageUnitPrice, IsBillable, IsPrepaid, AutomaticDiscountsDisabled, ManualPrice, ManualCost, OpenQty, EnablePO, CuryOrigUnitCost, OrigUnitCost, POCompleted, ProjectID, Scheduled, ShippedQty, UnassignedQty, UnitCost, UnitPrice
    '  )
    '  values 
    '"
    '            Dim sSqlNoteHeader As String = "
    'insert into [AcumaticaDB].[dbo].Note
    '(NoteID, 
    'NoteText, 
    'CompanyID, GraphType, EntityType, CompanyMask)
    'values 
    '"
    '            Dim sBuildServiceOrder As StringBuilder = New StringBuilder("")
    '            sBuildServiceOrder.Append(sSqlServiceOrderHeader)
    '            Dim sBuildFSSODet As StringBuilder = New StringBuilder("")
    '            sBuildFSSODet.Append(sSqlFSSODetheader)
    '            Dim sBuildNote As StringBuilder = New StringBuilder("")
    '            sBuildNote.Append(sSqlNoteHeader)
    '            ' write inserted values list
    '            For i As Integer = 0 To innerloopsize - 1
    '                Dim row1 As DataRow = Ticket_Data.Rows(k * maxinserts + i)
    '                ' gather and prep data
    '                'refnbr
    '                Dim refnbr As String = row1!ticketid1 ' should never be null
    '                If listRefNbr.Contains(refnbr) Then
    '                    Continue For ' duplicate ticket (caused by duplicate equipment data), skip
    '                Else
    '                    listRefNbr.Add(refnbr)
    '                End If
    '                'smequipmentid
    '                Dim SMEquipmentIDraw = row1!SMEquipmentID
    '                Dim SMEquipmentID As String = ""
    '                If IsDBNull(SMEquipmentIDraw) Then ' then we don't need this data
    '                    Continue For
    '                Else
    '                    SMEquipmentID = SMEquipmentIDraw
    '                End If
    '                'customer info
    '                Dim customerid As Integer = row1!customerid
    '                Dim sCustomerID As String = customerid.ToString()
    '                Dim customerlocationid As Integer = row1!customerlocationid
    '                Dim sCustomerLocationID As String = customerlocationid.ToString()
    '                Dim CBIDraw = row1!CBID
    '                Dim CBID As Integer = 440 ' default if null (set it as the billing ID for the TEST customer)
    '                Dim sCBID As String = CBID.ToString()
    '                Dim addressidraw = row1!addressid
    '                Dim addressid As Integer = 0 ' default if null
    '                Dim sAddressID As String = addressid.ToString()
    '                If IsDBNull(CBIDraw) Or IsDBNull(addressidraw) Then ' if either of these are null, then it is a weird customer. leave the entire customer field blank. PS it is already in the notes under account
    '                    sCustomerID = "NULL"
    '                    sCustomerLocationID = "NULL"
    '                    sCBID = "NULL"
    '                    sAddressID = "NULL"
    '                Else
    '                    CBID = CBIDraw
    '                    sCBID = CBID.ToString()
    '                    addressid = addressidraw
    '                    sAddressID = addressid.ToString()
    '                End If
    '                'date
    '                Dim date1raw = row1!date1
    '                Dim sDate1 As String = date1raw.ToString()
    '                'issue
    '                Dim issueRaw = row1!Issue
    '                Dim issue As String = ""
    '                If Not IsDBNull(issueRaw) Then
    '                    issue = issueRaw
    '                    issue = issue.Replace("'", "''")
    '                End If
    '                ' SOID - assume incremental increases
    '                Dim SOIDinsert As Integer = SOID
    '                SOID += 1
    '                ' get billing type
    '                'get billing type raw data
    '                Dim C_servicetyperaw = row1!C_ServiceType
    '                Dim C_ServiceType As String = ""
    '                If Not IsDBNull(C_servicetyperaw) Then
    '                    C_ServiceType = C_servicetyperaw
    '                End If
    '                Dim arearaw = row1!area
    '                Dim area As String = ""
    '                If Not IsDBNull(arearaw) Then
    '                    area = arearaw
    '                End If
    '                Dim categoryraw = row1!category
    '                Dim category As String = ""
    '                If Not IsDBNull(categoryraw) Then
    '                    category = categoryraw
    '                End If
    '                'analyze
    '                Dim kvpBilling As KeyValuePair(Of Integer, String) = GetBillingType(C_ServiceType, area, category)
    '                Dim inventoryID As Integer = kvpBilling.Key
    '                Dim trandesc As String = kvpBilling.Value
    '                ' grab note fields
    '                Dim subjectraw = row1!subject
    '                Dim subject As String = ""
    '                If Not IsDBNull(subjectraw) Then
    '                    subject = subjectraw
    '                End If
    '                Dim notesraw = row1!notes
    '                Dim notes As String = ""
    '                If Not IsDBNull(notesraw) Then
    '                    notes = notesraw
    '                End If
    '                Dim tankarearaw = row1!tankarea
    '                Dim tankarea As String = ""
    '                If Not IsDBNull(tankarearaw) Then
    '                    tankarea = tankarearaw
    '                End If
    '                Dim tankfeaturesraw = row1!tankfeatures
    '                Dim tankfeatures As String = ""
    '                If Not IsDBNull(tankfeaturesraw) Then
    '                    tankfeatures = tankfeaturesraw
    '                End If
    '                Dim descriptionraw = row1!description
    '                Dim description As String = ""
    '                If Not IsDBNull(descriptionraw) Then
    '                    description = descriptionraw
    '                End If
    '                Dim resolutionraw = row1!resolution
    '                Dim resolution As String = ""
    '                If Not IsDBNull(resolutionraw) Then
    '                    resolution = resolutionraw
    '                End If
    '                Dim accountraw = row1!account
    '                Dim account As String = ""
    '                If Not IsDBNull(accountraw) Then
    '                    account = accountraw
    '                End If
    '                Dim notetext As String = CombineNotetext(account, C_ServiceType, area, category, issue, tankarea, tankfeatures, subject, description, resolution, notes)
    '                ' get the noteid
    '                Dim noteid As String = GenerateGUID()

    '                ' prepare the insert queries
    '                ' FSServiceOrder
    '                sBuildServiceOrder.AppendFormat("('{1}', {2}, {2}, {3}, {3}, {4}, {5}, {5}, '{6}', '{6}', '{7}', {0}", vbCrLf, refnbr, sCustomerID, sCustomerLocationID, sCBID, sAddressID, sDate1, issue)
    '                sBuildServiceOrder.AppendFormat("1, 1, 0, 1, '{1}', ", vbCrLf, noteid)
    '                sBuildServiceOrder.AppendLine("
    '5, 'HSO',  1, 'SO', 23, 12, 'USD', 703221, 'M', 42, 'M', 'SD', 'C', 'T', 'NON', 'SP', 'C8F11D39-0D16-4CE4-9392-3FBBF5882CD4', 'SM206036', CURRENT_TIMESTAMP, 'C8F11D39-0D16-4CE4-9392-3FBBF5882CD4', 'SM206036', CURRENT_TIMESTAMP, 
    '  0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0)
    '")
    '                sBuildServiceOrder.Append(",")
    '                'FSSODet
    '                sBuildFSSODet.AppendFormat("('{1}', {2}, '{3}', '{3}', {4}, {5}, '{6}', {0}", vbCrLf, refnbr, sCustomerID, sDate1, inventoryID, SMEquipmentID, trandesc)
    '                Dim line As String = "{a}, "
    '                line = line.Replace("a", counter.ToString())
    '                sBuildFSSODet.Append(line)
    '                counter += 1
    '                sBuildFSSODet.AppendLine("
    '5, 'HSO', 10121, 'NONE', 23, 703221, 1, 'NO', 1, -1, 1, 1, '0001', 'SERVI', 1, 'I', 'L', 275, 276, 'CP', 1, 500, 125, 'NONTAXABLE', 'EA', 1, 'C8F11D39-0D16-4CE4-9392-3FBBF5882CD4', 'SM206036', CURRENT_TIMESTAMP, 'C8F11D39-0D16-4CE4-9392-3FBBF5882CD4', 'SM206036', CURRENT_TIMESTAMP, NEWID(), 
    '  0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0)
    '")
    '                sBuildFSSODet.Append(",")
    '                'note
    '                sBuildNote.AppendFormat("('{1}', {0}'{2}', {0}", vbCrLf, noteid, notetext)
    '                sBuildNote.AppendLine("5, 'PX.Objects.FS.ServiceOrderEntry', 'PX.Objects.FS.FSServiceOrder', 0xAAAA)")
    '                sBuildNote.AppendFormat("{0},", vbCrLf)
    '            Next
    '            sBuildServiceOrder.Remove(sBuildServiceOrder.Length - 1, 1)
    '            Dim sSqlServiceOrder As String = sBuildServiceOrder.ToString()
    '            ret.Add(sSqlServiceOrder)
    '            sBuildFSSODet.Remove(sBuildFSSODet.Length - 1, 1)
    '            Dim sSqlFSSODet As String = sBuildFSSODet.ToString()
    '            ret.Add(sSqlFSSODet)
    '            sBuildNote.Remove(sBuildNote.Length - 1, 1)
    '            Dim sSqlNote As String = sBuildNote.ToString()
    '            ret.Add(sSqlNote)
    '        Next

    '        Return ret
    '    End Function

    '    Private Function GetBillingType(ServiceType As String, area As String, category As String) As KeyValuePair(Of Integer, String)
    '        ' first check to see if it is a trailing cost
    '        Dim servicetypecategory As String = ServiceType + category
    '        servicetypecategory = servicetypecategory.ToUpper()
    '        If servicetypecategory.Contains("TRAILING") Then ' it is a trailing cost
    '            If servicetypecategory.Contains("ENG") Then ' it is a trailing cost eng
    '                Dim ret As KeyValuePair(Of Integer, String) = New KeyValuePair(Of Integer, String)(18057, "Trailing Cost Engineering")
    '                Return ret
    '            End If
    '            If servicetypecategory.Contains("WI") Then ' it is a trailing cost wi
    '                Dim ret As KeyValuePair(Of Integer, String) = New KeyValuePair(Of Integer, String)(18059, "Trailing Cost WI")
    '                Return ret
    '            End If
    '            If servicetypecategory.Contains("FL") Then ' it is a trailing cost fl
    '                Dim ret As KeyValuePair(Of Integer, String) = New KeyValuePair(Of Integer, String)(18058, "Trailing Cost FL")
    '                Return ret
    '            End If
    '            ' default to trailing cost sales
    '            Dim ret2 As KeyValuePair(Of Integer, String) = New KeyValuePair(Of Integer, String)(18057, "Trailing Cost Sales")
    '            Return ret2
    '        End If
    '        ' it is not a trailing cost
    '        If servicetypecategory.Contains("BILL") Then ' "service billing" or "billable service"
    '            Dim ret As KeyValuePair(Of Integer, String) = New KeyValuePair(Of Integer, String)(18055, "Billable")
    '            Return ret
    '        End If
    '        If servicetypecategory.Contains("WILL") Then '"goodwill"
    '            Dim ret As KeyValuePair(Of Integer, String) = New KeyValuePair(Of Integer, String)(18061, "Good Will")
    '            Return ret
    '        End If
    '        If servicetypecategory.Contains("WARRANTY") Then '"warranty"
    '            Dim ret As KeyValuePair(Of Integer, String) = New KeyValuePair(Of Integer, String)(18054, "Warranty")
    '            Return ret
    '        End If
    '        If area.ToUpper().Contains("WARRANTY") Then '"warranty"
    '            Dim ret As KeyValuePair(Of Integer, String) = New KeyValuePair(Of Integer, String)(18054, "Warranty")
    '            Return ret
    '        End If
    '        ' if it doesnt contain any of those, then we don't know
    '        Dim ret3 As KeyValuePair(Of Integer, String) = New KeyValuePair(Of Integer, String)(18060, "TBD")
    '        Return ret3
    '    End Function

    '    Private Function CombineNotetext(account As String, C_ServiceType As String, area As String, category As String, issue As String, tankarea As String, tankfeatures As String, subject As String, description As String, resolution As String, notes As String) As String
    '        Dim text As String = "Account: {0}
    '{1}
    '{2}
    '{3}
    '{4}
    '{5}
    '{6}
    '{7}
    '{8}
    '{9}
    '{10}
    '"
    '        Dim ret As String = String.Format(text, account, C_ServiceType, area, category, issue, tankarea, tankfeatures, subject, description, resolution, notes)
    '        ret = ret.Replace("'", "''") ' prep this string for insert
    '        Return ret
    '    End Function

    '    Private Function GetStartingSOID() As Integer
    '        Dim sSql As String = "select max(SOID) as SOID from [AcumaticaDB].[dbo].FSServiceOrder "
    '        Dim sconn = My.Settings.connAcu
    '        Dim result1 As DataTable = anonQuery(sconn, sSql)
    '        Dim max As Integer = result1.Rows(0)!SOID
    '        Dim ret As Integer = max + 1
    '        Return ret
    '    End Function

    '    Private Function ExecuteImportIntoAcuHSO(listSsql As List(Of String)) As Boolean
    '        Dim connstr As String = My.Settings.connAcu
    '        Dim countindex As Integer = 0
    '        Dim totalnumqueries As Integer = listSsql.Count
    '        While (countindex < totalnumqueries)
    '            ' insert into service order
    '            Dim ServiceOrderQuery As String = listSsql(countindex)
    '            Dim result1 As DataTable = anonQuery(connstr, ServiceOrderQuery)
    '            ' prep and insert FSSODet query
    '            Dim FSSODetQuery As String = listSsql(countindex + 1)
    '            Dim FSSODetQueryFinal As String = InsertSOIDsIntoFSSODetQuery(FSSODetQuery, result1)
    '            Dim rowsaffected As Integer = anonNonquery(connstr, FSSODetQueryFinal)
    '            ' insert Note
    '            Dim NoteQuery As String = listSsql(countindex + 2)
    '            rowsaffected = anonNonquery(connstr, NoteQuery)

    '            countindex += 3 ' increase by 3
    '        End While
    '        Return True
    '    End Function

    '    Private Function InsertSOIDsIntoFSSODetQuery(FSSODetQuery As String, result1 As DataTable) As String
    '        Dim ret As String = FSSODetQuery
    '        Dim numberofresults As Integer = result1.Rows.Count
    '        For i As Integer = 0 To numberofresults - 1
    '            Dim stringtoreplace As String = "{" + i.ToString() + "}"
    '            Dim SOIDnumber As Integer = result1.Rows(i)!SOID
    '            Dim stringtoreplacewith As String = SOIDnumber.ToString()
    '            ret = ret.Replace(stringtoreplace, stringtoreplacewith)
    '        Next
    '        Return ret
    '    End Function
    '#End Region

    '#Region "Acumatica Insert Equipment From Saleslogix"
    '    Dim dictWarrterms_excel As Dictionary(Of String, Double) = Nothing
    '    Dim listlistOEMData As List(Of List(Of String)) = Nothing
    '    Dim listUnfoundOemNames As List(Of String) = New List(Of String)
    '    Dim listCountUnfoundOemNames As List(Of Integer) = New List(Of Integer)
    '    Dim autoserialid As Integer = 1

    '    ''' <summary>
    '    ''' Call this function to import equipment data from saleslogix into acumatica workflow test. delete all equipment records before running this (delete FROM [AcumaticaDB].[dbo].[FSEquipment]).
    '    ''' </summary>
    '    Private Sub AcumaticaInsertEquipmentFromSaleslogix()
    '        Dim C_Equipment_Data As DataTable = GetRawDataFromSaleslogix()
    '        Dim listSsql As List(Of String) = PrepInsertQuery(C_Equipment_Data)
    '        Dim unfound As Integer = OutputListOfUnfound()
    '        Dim success As Boolean = ExecuteImportIntoAcu(listSsql)
    '    End Sub

    '    Private Function GetRawDataFromSaleslogix() As DataTable
    '        Console.WriteLine("Getting Clean Data...")
    '        Dim result1 As DataTable = GetAllWithNoDuplicateSerial()
    '        Console.WriteLine(String.Format("{0} Rows Found", result1.Rows.Count))
    '        Console.WriteLine("Getting Duplicate/Constant Data...")
    '        Dim result2 As DataTable = GetAllWithDuplicateSerialConstantOrdernoDrano()
    '        Console.WriteLine(String.Format("{0} Rows Found", result2.Rows.Count))
    '        Console.WriteLine("Combining Duplicate/Constant Data...")
    '        Dim consolidated1 As List(Of DataRow) = CombineDuplicatesWithConstant(result2, result1)
    '        Console.WriteLine(String.Format("{0} Rows Returned", consolidated1.Count))
    '        Console.WriteLine(String.Format("{0} Rows Found", result1.Rows.Count))
    '        Console.WriteLine("Getting Duplicate/Varying Data...")
    '        Dim result3 As DataTable = GetAllWithDuplicateSerialVaryingOrdernoDrano()
    '        Console.WriteLine(String.Format("{0} Rows Found", result3.Rows.Count))
    '        Console.WriteLine("Combining Duplicate/Constant Data...")
    '        Dim consolidated2 As List(Of DataRow) = CombineDuplicatesWithVarying(result3, result1)
    '        Console.WriteLine(String.Format("{0} Rows Returned", consolidated2.Count))
    '        Console.WriteLine(String.Format("{0} Rows Found", result1.Rows.Count))
    '        Return result1
    '    End Function

    '    Private Function GetAllWithNoDuplicateSerial() As DataTable
    '        Dim sSql As String = "
    '  select SERIAL, ORDERNO, DATEMAN, DRANO, TANKSIZE, OEM, WARRTERMS, CURRACCOUNTID
    '  from [SALESLOGIX].[sysdba].[C_EQUIPMENT]
    '  where serial not in 
    '  (
    '    select serial as numgr1
    '    from 
    '    (
    '      select serial, count(*) as number
    '      from [SALESLOGIX].[sysdba].[C_EQUIPMENT]
    '      where serial is not null and serial <> ''
    '      group by serial
    '     -- order by number desc
    '    ) a
    '    where number > 1
    '  )
    '  and serial is not null and serial <> ''
    '  order by serial
    '"
    '        Dim connstr As String = "Data Source=UPFNASQL;Initial Catalog=SALESLOGIX;User Id=upfront;Password=miep4lad;Application Name=DBFinder;"
    '        Dim result1 As DataTable = anonQuery(connstr, sSql)
    '        Return result1
    '    End Function

    '    Private Function GetAllWithDuplicateSerialConstantOrdernoDrano() As DataTable
    '        Dim sSql As String = "
    '  select SERIAL, ORDERNO, DATEMAN, DRANO, TANKSIZE, OEM, WARRTERMS, CURRACCOUNTID
    '  from [SALESLOGIX].[sysdba].[C_EQUIPMENT] a
    '  where serial in 
    '  (
    '    select serial as numgr1
    '    from 
    '    (
    '      select serial, count(*) as number
    '      from [SALESLOGIX].[sysdba].[C_EQUIPMENT]
    '      where serial is not null and serial <> ''
    '      group by serial
    '    ) a
    '    where number > 1
    '  )
    '  and serial is not null and serial <> ''
    '  and 
    '  (
    '    select count(distinct orderno)
    '    from [SALESLOGIX].[sysdba].[C_EQUIPMENT] b
    '    where b.serial = a.serial
    '    and orderno <> ''
    '  ) <= 1
    '  and 
    '  (
    '    select count(distinct drano)
    '    from [SALESLOGIX].[sysdba].[C_EQUIPMENT] b
    '    where b.serial = a.serial
    '    and drano <> ''
    '  ) <= 1
    '  order by serial
    '"
    '        Dim connstr As String = "Data Source=UPFNASQL;Initial Catalog=SALESLOGIX;User Id=upfront;Password=miep4lad;Application Name=DBFinder;"
    '        Dim result1 As DataTable = anonQuery(connstr, sSql)
    '        Return result1
    '    End Function

    '    Private Function GetAllWithDuplicateSerialVaryingOrdernoDrano() As DataTable
    '        Dim sSql As String = "
    'select SERIAL, ORDERNO, DATEMAN, DRANO, TANKSIZE, OEM, WARRTERMS, CURRACCOUNTID
    '  from [SALESLOGIX].[sysdba].[C_EQUIPMENT] a
    '  where serial in 
    '  (
    '    select serial as numgr1
    '    from 
    '    (
    '      select serial, count(*) as number
    '      from [SALESLOGIX].[sysdba].[C_EQUIPMENT]
    '      where serial is not null and serial <> ''
    '      group by serial
    '    ) a
    '    where number > 1
    '  )
    '  and serial is not null and serial <> ''
    '  and 
    '  (
    '    (
    '      select count(distinct orderno)
    '      from [SALESLOGIX].[sysdba].[C_EQUIPMENT] b
    '      where b.serial = a.serial
    '      and orderno <> ''
    '    ) > 1
    '    or 
    '    (
    '      select count(distinct drano)
    '      from [SALESLOGIX].[sysdba].[C_EQUIPMENT] b
    '      where b.serial = a.serial
    '      and drano <> ''
    '    ) > 1
    '  )
    '  order by serial
    '"
    '        Dim connstr As String = "Data Source=UPFNASQL;Initial Catalog=SALESLOGIX;User Id=upfront;Password=miep4lad;Application Name=DBFinder;"
    '        Dim result1 As DataTable = anonQuery(connstr, sSql)
    '        Return result1
    '    End Function

    '    Private Function CombineDuplicatesWithConstant(result2 As DataTable, tableToAddRowsTo As DataTable) As List(Of DataRow)
    '        Dim curSerial As String = ""
    '        Dim curList As List(Of DataRow) = New List(Of DataRow)
    '        Dim ret As List(Of DataRow) = New List(Of DataRow)
    '        For Each row1 As DataRow In result2.Rows
    '            Dim rowSerial As String = row1!SERIAL
    '            rowSerial = rowSerial.Trim()
    '            rowSerial = rowSerial.ToUpper()
    '            If rowSerial <> curSerial Then
    '                If curList.Count > 0 Then
    '                    ' do this after every group
    '                    Dim add As DataRow = ProcessGroupOfDuplicateRowWithConstant(curList, tableToAddRowsTo)
    '                    ret.Add(add)
    '                End If
    '                ' do this the first time, and after every group
    '                curList = New List(Of DataRow)
    '                curSerial = rowSerial
    '            End If
    '            ' add row to group
    '            curList.Add(row1)
    '        Next
    '        Return ret
    '    End Function

    '    Private Function CombineDuplicatesWithVarying(result3 As DataTable, tableToAddRowsTo As DataTable) As List(Of DataRow)
    '        Dim curSerial As String = ""
    '        Dim curList As List(Of DataRow) = New List(Of DataRow)
    '        Dim ret As List(Of DataRow) = New List(Of DataRow)
    '        For Each row1 As DataRow In result3.Rows
    '            Dim rowSerial As String = row1!SERIAL
    '            rowSerial = rowSerial.Trim()
    '            rowSerial = rowSerial.ToUpper()
    '            If rowSerial <> curSerial Then
    '                If curList.Count > 0 Then
    '                    ' do this after every group
    '                    Dim add As DataRow = ProcessGroupOfDuplicateRowWithVarying(curList, tableToAddRowsTo)
    '                    ret.Add(add)
    '                End If
    '                ' do this the first time, and after every group
    '                curList = New List(Of DataRow)
    '                curSerial = rowSerial
    '            End If
    '            ' add row to group
    '            curList.Add(row1)
    '        Next
    '        Return ret
    '    End Function

    '    Private Function ProcessGroupOfDuplicateRowWithConstant(curList As List(Of DataRow), tableToAddRowTo As DataTable) As DataRow
    '        ' create the new row
    '        Dim ret As DataRow = tableToAddRowTo.NewRow()
    '        ' add serial number
    '        Dim serial As String = curList(0)!SERIAL
    '        ret!SERIAL = serial
    '        ' add order number
    '        Dim listOrderno As List(Of String) = New List(Of String)
    '        For Each row1 As DataRow In curList
    '            Dim row1raw = row1!ORDERNO
    '            Dim orderno As String
    '            If IsDBNull(row1raw) Then
    '                orderno = ""
    '            Else
    '                orderno = row1raw
    '                orderno = orderno.Trim()
    '            End If
    '            listOrderno.Add(orderno)
    '        Next
    '        Dim maxlength As Integer = -1
    '        Dim choice As String = ""
    '        For Each orderno As String In listOrderno
    '            If orderno.Length > maxlength Then ' choose the longest
    '                choice = orderno
    '                maxlength = orderno.Length
    '            End If
    '        Next
    '        ret!ORDERNO = choice
    '        ' add drawing number
    '        Dim listdrano As List(Of String) = New List(Of String)
    '        For Each row1 As DataRow In curList
    '            Dim row1raw = row1!DRANO
    '            Dim drano As String
    '            If IsDBNull(row1raw) Then
    '                drano = ""
    '            Else
    '                drano = row1raw
    '                drano = drano.Trim()
    '            End If
    '            listdrano.Add(drano)
    '        Next
    '        maxlength = -1
    '        choice = ""
    '        For Each drano As String In listdrano
    '            If drano.Length > maxlength Then ' choose the longest
    '                choice = drano
    '                maxlength = drano.Length
    '            End If
    '        Next
    '        ret!DRANO = choice
    '        ' add tanksize
    '        Dim listtanksize As List(Of String) = New List(Of String)
    '        For Each row1 As DataRow In curList
    '            Dim row1raw = row1!TANKSIZE
    '            Dim tanksize As String
    '            If IsDBNull(row1raw) Then
    '                tanksize = ""
    '            Else
    '                tanksize = row1raw
    '                tanksize = tanksize.Trim()
    '            End If
    '            listtanksize.Add(tanksize)
    '        Next
    '        maxlength = -1
    '        choice = ""
    '        For Each tanksize As String In listtanksize
    '            If tanksize.Length > maxlength Then ' choose the longest
    '                choice = tanksize
    '                maxlength = tanksize.Length
    '            End If
    '        Next
    '        ret!TANKSIZE = choice
    '        ' add oem
    '        Dim listoem As List(Of String) = New List(Of String)
    '        For Each row1 As DataRow In curList
    '            Dim row1raw = row1!OEM
    '            Dim oem As String
    '            If IsDBNull(row1raw) Then
    '                oem = ""
    '            Else
    '                oem = row1raw
    '            End If
    '            listoem.Add(oem)
    '        Next
    '        maxlength = -1
    '        choice = ""
    '        For Each oem As String In listoem
    '            If oem.Length > maxlength Then ' choose the longest
    '                choice = oem
    '                maxlength = oem.Length
    '            End If
    '        Next
    '        ret!OEM = choice
    '        ' add warranty terms
    '        Dim listwarrterms As List(Of String) = New List(Of String)
    '        For Each row1 As DataRow In curList
    '            Dim row1raw = row1!WARRTERMS
    '            Dim warrterms As String
    '            If IsDBNull(row1raw) Then
    '                warrterms = ""
    '            Else
    '                warrterms = row1raw
    '            End If
    '            listwarrterms.Add(warrterms)
    '        Next
    '        maxlength = -1
    '        choice = ""
    '        For Each warrterms As String In listwarrterms
    '            If warrterms.Length > maxlength Then ' choose the longest
    '                choice = warrterms
    '                maxlength = warrterms.Length
    '            End If
    '        Next
    '        ret!WARRTERMS = choice
    '        ' add date manufactured
    '        Dim listdateman As List(Of Date) = New List(Of Date)
    '        For Each row1 As DataRow In curList
    '            Dim row1raw = row1!DATEMAN
    '            Dim dateman As Date
    '            If IsDBNull(row1raw) Then
    '                dateman = Date.Parse("01-01-1990 00:00:00.000")
    '            Else
    '                If TypeOf (row1raw) Is Date Then
    '                    dateman = row1raw
    '                ElseIf TypeOf (row1raw) Is String Then
    '                    dateman = Date.Parse(row1raw)
    '                End If
    '            End If
    '            listdateman.Add(dateman)
    '        Next
    '        Dim datechoice As Date = Date.Parse("01-01-1990 00:00:00.000")
    '        For Each dateman As Date In listdateman
    '            If datechoice = Date.Parse("01-01-1990 00:00:00.000") Then
    '                datechoice = dateman ' choose the valid date
    '            ElseIf dateman = Date.Parse("01-01-1990 00:00:00.000") Then
    '                datechoice = datechoice
    '            ElseIf datechoice < dateman Then
    '                datechoice = datechoice
    '            Else
    '                datechoice = dateman
    '            End If
    '        Next
    '        ret!DATEMAN = datechoice
    '        ' add account id in case oem is nothing
    '        Dim listcurraccountid As List(Of String) = New List(Of String)
    '        For Each row1 As DataRow In curList
    '            Dim row1raw = row1!CURRACCOUNTID
    '            Dim curraccountid As String
    '            If IsDBNull(row1raw) Then
    '                curraccountid = ""
    '            Else
    '                curraccountid = row1raw
    '            End If
    '            listcurraccountid.Add(curraccountid)
    '        Next
    '        maxlength = -1
    '        choice = ""
    '        For Each curraccountid As String In listcurraccountid
    '            If curraccountid.Length > maxlength Then ' choose the longest
    '                choice = curraccountid
    '                maxlength = curraccountid.Length
    '            End If
    '        Next
    '        ret!CURRACCOUNTID = choice
    '        ' add newly created row
    '        tableToAddRowTo.Rows.Add(ret)
    '        Return ret
    '    End Function

    '    Private Function ProcessGroupOfDuplicateRowWithVarying(curList As List(Of DataRow), tableToAddRowTo As DataTable) As DataRow
    '        ' create the new row
    '        Dim ret As DataRow = tableToAddRowTo.NewRow()
    '        ' add serial number
    '        Dim serial As String = curList(0)!SERIAL
    '        ret!SERIAL = serial
    '        ' add orderno
    '        Dim listOrderno As List(Of String) = New List(Of String)
    '        For Each row1 As DataRow In curList
    '            Dim row1raw = row1!ORDERNO
    '            Dim orderno As String
    '            If IsDBNull(row1raw) Then
    '                orderno = ""
    '            Else
    '                orderno = row1raw
    '                orderno = orderno.Trim()
    '                If orderno.Length > 0 Then
    '                    listOrderno.Add(orderno)
    '                End If
    '            End If
    '        Next
    '        Dim ordernostr As String = ""
    '        For i As Integer = 0 To listOrderno.Count - 1
    '            If i = 1 Then
    '                ordernostr += listOrderno(i)
    '            Else
    '                ordernostr += "_&_" & listOrderno(i)
    '            End If
    '        Next
    '        ret!ORDERNO = ordernostr
    '        ' add drano
    '        Dim listDrano As List(Of String) = New List(Of String)
    '        For Each row1 As DataRow In curList
    '            Dim row1raw = row1!DRANO
    '            Dim drano As String
    '            If IsDBNull(row1raw) Then
    '                drano = ""
    '            Else
    '                drano = row1raw
    '                drano = drano.Trim()
    '                If drano.Length > 0 Then
    '                    listDrano.Add(drano)
    '                End If
    '            End If
    '        Next
    '        Dim dranostr As String = ""
    '        For i As Integer = 0 To listDrano.Count - 1
    '            If i = 1 Then
    '                dranostr += listDrano(i)
    '            Else
    '                dranostr += "_&_" & listDrano(i)
    '            End If
    '        Next
    '        ret!DRANO = dranostr
    '        ' add tanksize
    '        Dim listTanksize As List(Of String) = New List(Of String)
    '        For Each row1 As DataRow In curList
    '            Dim row1raw = row1!TANKSIZE
    '            Dim tanksize As String
    '            If IsDBNull(row1raw) Then
    '                tanksize = ""
    '            Else
    '                tanksize = row1raw
    '                tanksize = tanksize.Trim()
    '                If tanksize.Length > 0 Then
    '                    listTanksize.Add(tanksize)
    '                End If
    '            End If
    '        Next
    '        Dim tanksizestr As String = ""
    '        For i As Integer = 0 To listTanksize.Count - 1
    '            If i = 1 Then
    '                tanksizestr += listTanksize(i)
    '            Else
    '                tanksizestr += "_&_" & listTanksize(i)
    '            End If
    '        Next
    '        ret!TANKSIZE = tanksizestr
    '        ' add oem
    '        Dim listoem As List(Of String) = New List(Of String)
    '        For Each row1 As DataRow In curList
    '            Dim row1raw = row1!OEM
    '            Dim oem As String
    '            If IsDBNull(row1raw) Then
    '                oem = ""
    '            Else
    '                oem = row1raw
    '            End If
    '            listoem.Add(oem)
    '        Next
    '        Dim maxlength = -1
    '        Dim choice = ""
    '        For Each oem As String In listoem
    '            If oem.Length > maxlength Then ' choose the longest
    '                choice = oem
    '                maxlength = oem.Length
    '            End If
    '        Next
    '        ret!OEM = choice
    '        ' add warranty terms
    '        Dim listwarrterms As List(Of String) = New List(Of String)
    '        For Each row1 As DataRow In curList
    '            Dim row1raw = row1!WARRTERMS
    '            Dim warrterms As String
    '            If IsDBNull(row1raw) Then
    '                warrterms = ""
    '            Else
    '                warrterms = row1raw
    '            End If
    '            listwarrterms.Add(warrterms)
    '        Next
    '        maxlength = -1
    '        choice = ""
    '        For Each warrterms As String In listwarrterms
    '            If warrterms.Length > maxlength Then ' choose the longest
    '                choice = warrterms
    '                maxlength = warrterms.Length
    '            End If
    '        Next
    '        ret!WARRTERMS = choice
    '        ' add date manufactured
    '        Dim listdateman As List(Of Date) = New List(Of Date)
    '        For Each row1 As DataRow In curList
    '            Dim row1raw = row1!DATEMAN
    '            Dim dateman As Date
    '            If IsDBNull(row1raw) Then
    '                dateman = Date.Parse("01-01-1990 00:00:00.000")
    '            Else
    '                If TypeOf (row1raw) Is Date Then
    '                    dateman = row1raw
    '                ElseIf TypeOf (row1raw) Is String Then
    '                    dateman = Date.Parse(row1raw)
    '                End If
    '            End If
    '            listdateman.Add(dateman)
    '        Next
    '        Dim datechoice As Date = Date.Parse("01-01-1990 00:00:00.000")
    '        For Each dateman As Date In listdateman
    '            If datechoice = Date.Parse("01-01-1990 00:00:00.000") Then
    '                datechoice = dateman ' choose the valid date
    '            ElseIf dateman = Date.Parse("01-01-1990 00:00:00.000") Then
    '                datechoice = datechoice
    '            ElseIf datechoice < dateman Then
    '                datechoice = datechoice
    '            Else
    '                datechoice = dateman
    '            End If
    '        Next
    '        ret!DATEMAN = datechoice
    '        ' add account id in case oem is nothing
    '        Dim listcurraccountid As List(Of String) = New List(Of String)
    '        For Each row1 As DataRow In curList
    '            Dim row1raw = row1!CURRACCOUNTID
    '            Dim curraccountid As String
    '            If IsDBNull(row1raw) Then
    '                curraccountid = ""
    '            Else
    '                curraccountid = row1raw
    '            End If
    '            listcurraccountid.Add(curraccountid)
    '        Next
    '        maxlength = -1
    '        choice = ""
    '        For Each curraccountid As String In listcurraccountid
    '            If curraccountid.Length > maxlength Then ' choose the longest
    '                choice = curraccountid
    '                maxlength = curraccountid.Length
    '            End If
    '        Next
    '        ret!CURRACCOUNTID = choice
    '        ' add newly created row
    '        tableToAddRowTo.Rows.Add(ret)
    '        Return ret
    '    End Function

    '    Private Function PrepStringForInsert(str As String, maxlength As Integer) As String
    '        str = str.Trim()
    '        If str.Length > maxlength Then
    '            str = str.Substring(0, maxlength)
    '        End If
    '        str = str.Replace("'", "''")
    '        Return str
    '    End Function

    '    Private Function PrepInsertQuery(C_Equipment_Data As DataTable) As List(Of String)
    '        ' constants for the max length of string inserts
    '        Const maxSerialRef As Integer = 12 ' refnbr insert is 15 (-3 for SME)
    '        Const maxSerial As Integer = 60
    '        Const maxOrderno As Integer = 20 ' tagnbr
    '        Const maxDrano As Integer = 30 ' registration nbr
    '        Const maxDescr As Integer = 255

    '        ' first, decide how many queries to write/how much to break up the data
    '        Const maxinserts As Integer = 1000
    '        Dim numinserts As Integer = C_Equipment_Data.Rows.Count
    '        Dim numqueries As Integer = numinserts \ maxinserts + 1 ' integer division
    '        Dim ret As List(Of String) = New List(Of String)
    '        For k As Integer = 0 To numqueries - 1
    '            ' write sql statement header
    '            Dim sBuild As StringBuilder = New StringBuilder("")
    '            sBuild.AppendLine("Insert into [AcumaticaDB].[dbo].[FSEquipment] ")
    '            sBuild.AppendLine("(refnbr, serialnumber, descr, RegistrationNbr, tagnbr, salesdate, CpnyWarrantyValue, CpnyWarrantyType, CpnyWarrantyEndDate, ")
    '            sBuild.AppendLine("ownerid, customerid, LocationType, CustomerLocationID, OwnerType, Status, EquipmentTypeID, IsVehicle, RequireMaintenance, ResourceEquipment, ")
    '            sBuild.AppendLine("companyid, axles, FuelTank1, FuelTank2, GrossVehicleWeight, MaxMiles, PurchAmount, SourceType, SubItemID, TareWeight, VendorWarrantyType, WeightCapacity, ")
    '            sBuild.AppendLine("CreatedByID, CreatedByScreenID, CreatedDateTime, LastModifiedByID, LastModifiedByScreenID, LastModifiedDateTime, ")
    '            sBuild.AppendLine("NoteID, DeletedDatabaseRecord) ")
    '            sBuild.AppendLine("values ")
    '            ' decide size of inner loop
    '            Dim innerloopsize As Integer
    '            If k = numqueries - 1 Then ' this is the last inner loop
    '                innerloopsize = numinserts Mod maxinserts
    '            Else
    '                innerloopsize = maxinserts
    '            End If
    '            ' write inserted values list
    '            For i As Integer = 0 To innerloopsize - 1
    '                Dim row1 As DataRow = C_Equipment_Data.Rows(k * maxinserts + i)
    '                ' gather and prep data
    '                ' serial (never null) and sme
    '                Dim serial As String = row1!SERIAL
    '                serial = PrepStringForInsert(serial, maxSerial)
    '                Dim serialShort As String = ""
    '                If serial.Length > maxSerialRef Then
    '                    serialShort = String.Format("AUTO{0:0000000}", autoserialid) ' 7 digit auto ids
    '                    autoserialid += 1
    '                Else
    '                    serialShort = serial
    '                End If
    '                Dim refnbr As String = String.Format("SME{0}", serialShort)
    '                ' orderno -> tagnbr
    '                Dim row1raw = row1!ORDERNO
    '                Dim orderno As String
    '                If IsDBNull(row1raw) Then
    '                    orderno = ""
    '                Else
    '                    orderno = row1raw
    '                    orderno = PrepStringForInsert(orderno, maxOrderno)
    '                End If
    '                ' drano -> registration nbr
    '                row1raw = row1!DRANO
    '                Dim drano As String
    '                If IsDBNull(row1raw) Then
    '                    drano = ""
    '                Else
    '                    drano = row1raw
    '                    drano = PrepStringForInsert(drano, maxDrano)
    '                End If
    '                ' tanksize -> descr
    '                row1raw = row1!TANKSIZE
    '                Dim tanksize As String
    '                If IsDBNull(row1raw) Then
    '                    tanksize = ""
    '                Else
    '                    tanksize = row1raw
    '                    tanksize = PrepStringForInsert(tanksize, maxDescr)
    '                End If
    '                ' dateman -> salesdate
    '                row1raw = row1!DATEMAN
    '                Dim dateman As Date
    '                If IsDBNull(row1raw) Then
    '                    dateman = Date.Parse("01-01-1990 00:00:00.000")
    '                Else
    '                    If TypeOf (row1raw) Is Date Then
    '                        dateman = row1raw
    '                    ElseIf TypeOf (row1raw) Is String Then
    '                        dateman = Date.Parse(row1raw)
    '                    End If
    '                End If
    '                Dim datemanstr As String = dateman.ToString()
    '                ' warrterms -> cpnywarrantyvalue, cpnywarrantytype, cpnywarrtyenddate
    '                row1raw = row1!WARRTERMS
    '                Dim warrterms As String
    '                If IsDBNull(row1raw) Then
    '                    warrterms = "NULL"
    '                Else
    '                    warrterms = row1raw
    '                End If
    '                warrterms = warrterms.Trim()
    '                Dim listwarrantydata As List(Of String) = CalculateWarrantyData(dateman, warrterms)
    '                ' oem -> Baccountid, deflocationid
    '                row1raw = row1!OEM
    '                Dim oem As String
    '                If IsDBNull(row1raw) Then
    '                    oem = "NULL"
    '                Else
    '                    oem = row1raw
    '                End If
    '                oem = oem.Trim().ToUpper()
    '                ' check if it is a non info oem, then switch to end user
    '                Const retailstring As String = "RETAIL;NULL;"
    '                If retailstring.Contains(oem) Then
    '                    row1raw = row1!CURRACCOUNTID
    '                    Dim curraccountid As String
    '                    If IsDBNull(row1raw) Then
    '                        curraccountid = ""
    '                    Else
    '                        curraccountid = row1raw
    '                    End If
    '                    oem = GetEndUserName(curraccountid)
    '                    oem = oem.Trim().ToUpper()
    '                End If
    '                Dim listCustomerData As List(Of String) = CalculateOEMCustomerData(oem)
    '                If listCustomerData.Count = 0 Then
    '                    Continue For ' no match found. skip this one for now
    '                End If
    '                ' Create the entry
    '                sBuild.AppendLine("")
    '                sBuild.AppendFormat("('{1}', '{2}', '{3}', '{4}', '{5}', {0}", vbCrLf, refnbr, serial, tanksize, drano, orderno)
    '                sBuild.AppendFormat("'{1}', {2}, {3}, {4}, {0}", vbCrLf, datemanstr, listwarrantydata(0), listwarrantydata(1), listwarrantydata(2))
    '                sBuild.AppendFormat("{1}, {1}, 'CU', {2}, 'TP', 'A', 13, 0, 1, 0, {0}", vbCrLf, listCustomerData(1), listCustomerData(2))
    '                sBuild.AppendLine("5, 0, 0.0, 0.0, 0.0, 0.0, 0.0, 'SME', 125, 0.0, 'M', 0.0, ")
    '                sBuild.AppendLine("'C8F11D39-0D16-4CE4-9392-3FBBF5882CD4', 'FS205000', CURRENT_TIMESTAMP, ")
    '                sBuild.AppendLine("'C8F11D39-0D16-4CE4-9392-3FBBF5882CD4', 'FS205000', CURRENT_TIMESTAMP, ")
    '                sBuild.AppendLine("NEWID(), 0)")
    '                sBuild.Append(",")
    '            Next
    '            sBuild.Remove(sBuild.Length - 1, 1)
    '            Dim sSql As String = sBuild.ToString()
    '            ret.Add(sSql)
    '        Next

    '        Return ret
    '    End Function

    '    ''' <summary>
    '    ''' this parses the warranty label and selects a warranty length based on that string. it then calculates the 
    '    ''' warranty end date for inclusion into the acumatica sql insert
    '    ''' </summary>
    '    ''' <param name="dateman"> the date manufactured, as date</param>
    '    ''' <param name="warrterms"> the warranty label, as string</param>
    '    ''' <returns>a list of string values: index 0 = the number for warranty value, index 1 = the warranty type (Y/M), 
    '    ''' index 2 = a string representation of the warranty end date. Includes ''.</returns>
    '    Private Function CalculateWarrantyData(dateman As Date, warrterms As String) As List(Of String)
    '        Dim ret As List(Of String) = New List(Of String)
    '        Dim dictWarrterms = GetDictionaryWarrterms()
    '        Dim term As Double = dictWarrterms(warrterms)
    '        If term = -1 Then ' cannot be set to null. set to 99 years for now. 99 year warranty means no warranty data available, per CJ.
    '            Dim iTerm0 = 99
    '            ret.Add(iTerm0.ToString())
    '            ret.Add("'Y'")
    '            Dim newdate0 As Date = dateman.AddYears(iTerm0)
    '            Dim datestr0 As String = newdate0.ToString()
    '            datestr0 = String.Format("'{0}'", datestr0)
    '            ret.Add(datestr0)
    '            Return ret
    '        End If
    '        If term = 1.1 Then
    '            ret.Add("13")
    '            ret.Add("'M'")
    '            Dim newdate As Date = dateman.AddMonths(13)
    '            Dim datestr As String = newdate.ToString()
    '            datestr = String.Format("'{0}'", datestr)
    '            ret.Add(datestr)
    '            Return ret
    '        End If
    '        Dim iTerm = Convert.ToInt32(term)
    '        ret.Add(iTerm.ToString())
    '        ret.Add("'Y'")
    '        Dim newdate2 As Date = dateman.AddYears(iTerm)
    '        Dim datestr2 As String = newdate2.ToString()
    '        datestr2 = String.Format("'{0}'", datestr2)
    '        ret.Add(datestr2)
    '        Return ret
    '    End Function

    '    ''' <summary>
    '    ''' creates the dictionary of warrterms to be used later in calculating warranty data
    '    ''' </summary>
    '    ''' <returns>a dictionary of warrterms</returns>
    '    Private Function GetDictionaryWarrterms() As Dictionary(Of String, Double)
    '        If dictWarrterms_excel IsNot Nothing Then
    '            Return dictWarrterms_excel
    '        End If
    '        Const warrterms_excel_file = "C:\Users\cbaumgartner\Documents\warranty_terms.csv"
    '        Dim lines As String() = File.ReadAllLines(warrterms_excel_file)
    '        Dim ret As Dictionary(Of String, Double) = New Dictionary(Of String, Double)(StringComparer.OrdinalIgnoreCase)
    '        Dim sep As Char() = {","c}
    '        For Each line As String In lines
    '            Dim parts As String() = line.Split(sep)
    '            Dim warrterms As String = parts(0).Trim()
    '            If ret.ContainsKey(warrterms) Then
    '                Continue For
    '            End If
    '            Dim secondpart As String = parts(1).Replace(vbCrLf, "").Trim()
    '            Dim term As Double
    '            If secondpart = "NULL" Then
    '                term = -1
    '            Else
    '                term = Double.Parse(secondpart)
    '            End If
    '            ret.Add(warrterms, term)
    '        Next
    '        dictWarrterms_excel = ret
    '        Return ret
    '    End Function

    '    ''' <summary>
    '    ''' takes the oem listed in saleslogix and finds the appropriate acumatica customer and info. 
    '    ''' based on string searching all words
    '    ''' </summary>
    '    ''' <param name="oem">the oem listed in saleslogix, but already trimmed and uppercase</param>
    '    ''' <returns>a list of strings: index 0 = acctname, index 1 = accountid, index2 = deflocationid. includes ''.
    '    ''' Or, returns new list if no matches found</returns>
    '    Private Function CalculateOEMCustomerData(oem As String) As List(Of String)
    '        If listlistOEMData Is Nothing Then
    '            listlistOEMData = New List(Of List(Of String))
    '            listlistOEMData = GetOverrideDataFromExcel()
    '        End If
    '        ' check if a match already exists in the list
    '        For Each list1 As List(Of String) In listlistOEMData
    '            If list1(0) = oem Then ' found a match
    '                Dim acctname As String = list1(1)
    '                Dim baccountid As String = list1(2)
    '                Dim deflocationid As String = list1(3)
    '                Dim ret As List(Of String) = New List(Of String)
    '                ret.Add("'" + acctname + "'")
    '                ret.Add(baccountid)
    '                ret.Add(deflocationid)
    '                Return ret
    '            End If
    '        Next
    '        ' check if a match already exists in the list with commas removed
    '        If oem.Contains(",") Then
    '            Dim oemNoCommas As String = oem.Replace(",", "")
    '            For Each list1 As List(Of String) In listlistOEMData
    '                If list1(0) = oemNoCommas Then ' found a match
    '                    Dim acctname As String = list1(1)
    '                    Dim baccountid As String = list1(2)
    '                    Dim deflocationid As String = list1(3)
    '                    Dim ret As List(Of String) = New List(Of String)
    '                    ret.Add("'" + acctname + "'")
    '                    ret.Add(baccountid)
    '                    ret.Add(deflocationid)
    '                    Return ret
    '                End If
    '            Next
    '        End If
    '        ' check if this is already in the skip list
    '        Dim index As Integer = listUnfoundOemNames.IndexOf(oem)
    '        If index <> -1 Then
    '            listCountUnfoundOemNames(index) = listCountUnfoundOemNames(index) + 1
    '            Return New List(Of String)
    '        End If
    '        ' no match, search database for oem
    '        ' split string into parts
    '        Dim sep As Char() = {" "c}
    '        Dim parts As String() = oem.Split(sep)
    '        Dim num As Integer = parts.Length - 1
    '        ' search for the whole title, taking off words as from the end if unsuccessful
    '        Dim i As Integer = num
    '        While i >= 0
    '            ' form name
    '            Dim curTryName As String = ""
    '            For j As Integer = 0 To i
    '                curTryName = curTryName + parts(j) + " "
    '            Next
    '            curTryName = curTryName.Substring(0, curTryName.Length - 1)
    '            curTryName = curTryName.Replace("'", "''") ' escape sequence the single quotations
    '            ' form search query
    '            Dim sSql2 As String = String.Format("select AcctName, BAccountID, DefLocationID from BAccount where companyid = 5 and type = 'CU' and acctname like '%{0}%'", curTryName)
    '            Dim connstr As String = My.Settings.connAcu
    '            Dim result1 As DataTable = anonQuery(connstr, sSql2)
    '            If result1.Rows.Count = 1 Then ' found match
    '                Dim acctname As String = result1.Rows(0)!AcctName
    '                Dim baccountid As String = result1.Rows(0)!BAccountID
    '                Dim deflocationid As String = result1.Rows(0)!DefLocationID
    '                Dim newentry As List(Of String) = New List(Of String)
    '                newentry.Add(oem)
    '                newentry.Add("'" + acctname + "'")
    '                newentry.Add(baccountid)
    '                newentry.Add(deflocationid)
    '                listlistOEMData.Add(newentry)
    '                Dim ret As List(Of String) = New List(Of String)
    '                ret.Add(newentry(1))
    '                ret.Add(newentry(2))
    '                ret.Add(newentry(3))
    '                Return ret
    '            End If
    '            i = i - 1
    '        End While

    '        ' all found names inserted. unfound at this point is either null or leos welding. insert into defunct
    '        Dim ret2 As List(Of String) = New List(Of String)
    '        ret2.Add("Defunct")
    '        ret2.Add("9728")
    '        ret2.Add("12211")
    '        Return ret2

    '        ' no match found - require user override on excel
    '        Console.WriteLine("No match found for oem: " & oem)
    '        UpdateListOfUnfound(oem)
    '        Return New List(Of String)

    '    End Function

    '    Private Function GetEndUserName(curraccountid As String) As String
    '        Dim sSql2 As String = String.Format("select ACCOUNT from [SALESLOGIX].[sysdba].[ACCOUNT] where accountid = '{0}' ", curraccountid)
    '        Dim connstr As String = "Data Source=UPFNASQL;Initial Catalog=SALESLOGIX;User Id=upfront;Password=miep4lad;Application Name=DBFinder;"
    '        Dim result1 As DataTable = anonQuery(connstr, sSql2)
    '        If result1.Rows.Count = 1 Then
    '            Dim ret As String = result1.Rows(0)!ACCOUNT
    '            Return ret
    '        End If
    '        Return "NULL"
    '    End Function

    '    Private Function GetOverrideDataFromExcel() As List(Of List(Of String))
    '        Const oems_excel_file = "C:\Users\cbaumgartner\Documents\oem_match_overrides.csv"
    '        Dim lines As String() = File.ReadAllLines(oems_excel_file)
    '        Dim ret As List(Of List(Of String)) = New List(Of List(Of String))
    '        For Each line As String In lines
    '            Dim parts As String() = SplitCSVLine(line)
    '            Dim oemlisted As String = parts(0).Trim().ToUpper()
    '            If oemlisted = "" Or line = vbCrLf Then ' skip blank lines
    '                Continue For
    '            End If
    '            Dim acctname As String = parts(1)
    '            Dim BAccountID As String = parts(2)
    '            Dim deflocationID As String = parts(3).Replace(vbCrLf, "")
    '            Dim newentry As List(Of String) = New List(Of String)
    '            newentry.Add(oemlisted)
    '            newentry.Add(acctname)
    '            newentry.Add(BAccountID)
    '            newentry.Add(deflocationID)
    '            ret.Add(newentry)
    '        Next
    '        Return ret
    '    End Function

    '    Private Function SplitCSVLine(line As String) As String()
    '        line = line.Trim()
    '        Dim length As Integer = line.Length
    '        Dim commapos1 As Integer = -1
    '        Dim commapos2 As Integer = -1
    '        Dim commapos3 As Integer = -1
    '        Dim bQuotemode As Boolean = False
    '        For i As Integer = 0 To length - 1
    '            If line.Chars(i) = """"c Then
    '                bQuotemode = Not bQuotemode
    '            End If
    '            If Not bQuotemode Then
    '                If line.Chars(i) = ","c Then
    '                    ' set the commapos
    '                    If commapos1 = -1 Then
    '                        commapos1 = i
    '                    ElseIf commapos2 = -1 Then
    '                        commapos2 = i
    '                    ElseIf commapos3 = -1 Then
    '                        commapos3 = i
    '                    End If
    '                End If
    '            End If
    '        Next
    '        Dim str1 As String = line.Substring(0, commapos1)
    '        Dim str2 As String = line.Substring(commapos1 + 1, commapos2 - commapos1 - 1)
    '        Dim str3 As String = line.Substring(commapos2 + 1, commapos3 - commapos2 - 1)
    '        Dim str4 As String = line.Substring(commapos3 + 1)
    '        Dim liststring As List(Of String) = New List(Of String)
    '        liststring.Add(str1)
    '        liststring.Add(str2)
    '        liststring.Add(str3)
    '        liststring.Add(str4)
    '        ' remove quotes
    '        For j As Integer = 0 To liststring.Count - 1
    '            Dim i As Integer = 0
    '            While i < liststring(j).Length
    '                If liststring(j).Chars(i) = """" Then
    '                    If i < liststring(j).Length - 1 AndAlso liststring(j).Chars(i + 1) = """" Then
    '                        ' do nothing
    '                    Else
    '                        liststring(j) = liststring(j).Remove(i, 1)
    '                        i = -1
    '                    End If
    '                End If
    '                i += 1
    '            End While
    '        Next
    '        Dim ret As String() = liststring.ToArray()
    '        Return ret
    '    End Function

    '    Private Sub UpdateListOfUnfound(oem As String)
    '        listUnfoundOemNames.Add(oem)
    '        listCountUnfoundOemNames.Add(1)
    '    End Sub

    '    Private Function ExecuteImportIntoAcu(listSsql) As Boolean
    '        Dim connstr As String = My.Settings.connAcu
    '        For Each sSql As String In listSsql
    '            Dim rows As Integer = anonNonquery(connstr, sSql)
    '            Dim count = rows
    '        Next
    '        Return True
    '    End Function

    '    Private Class C_Equipment_Tank
    '        Dim serial As String
    '        Dim orderno As String
    '        Dim dateman As Date
    '        Dim drano As String
    '        Dim tanksize As String
    '        Dim oem As String
    '        Dim warrterms As String

    '        Public Sub New()
    '            serial = ""
    '            orderno = ""
    '            dateman = Nothing
    '            drano = ""
    '            tanksize = ""
    '            oem = ""
    '            warrterms = ""
    '        End Sub

    '        Public Sub New(sSerial As String, sOrderno As String, dDateman As Date, sDrano As String, sTanksize As String, sOem As String, sWarrterms As String)
    '            serial = sSerial
    '            orderno = sOrderno
    '            dateman = dDateman
    '            drano = sDrano
    '            tanksize = sTanksize
    '            oem = sOem
    '            warrterms = sWarrterms
    '        End Sub

    '        Public Sub New(sSerial As String, sOrderno As String, sDateman As String, sDrano As String, sTanksize As String, sOem As String, sWarrterms As String)
    '            serial = sSerial
    '            orderno = sOrderno
    '            Dim temp As Date
    '            If Date.TryParse(sDateman, temp) Then
    '                dateman = temp
    '            Else
    '                dateman = Nothing
    '            End If
    '            drano = sDrano
    '            tanksize = sTanksize
    '            oem = sOem
    '            warrterms = sWarrterms
    '        End Sub
    '    End Class

    '    Private Function OutputListOfUnfound() As Integer
    '        Const outputfile As String = "C:\Users\cbaumgartner\Documents\oem_unfound.csv"
    '        Dim sBuild As StringBuilder = New StringBuilder("")
    '        For i As Integer = 0 To listUnfoundOemNames.Count - 1
    '            sBuild.AppendFormat("{1},{2}{0}", vbCrLf, listUnfoundOemNames(i), listCountUnfoundOemNames(i))
    '        Next
    '        Dim sOut As String = sBuild.ToString()
    '        File.WriteAllText(outputfile, sOut)
    '        Return listUnfoundOemNames.Count
    '    End Function
    '#End Region

    '#Region "Postpost"

    '    Private Sub DoPDFStuff()
    '        Const startno As Integer = 206852
    '        Const endno As Integer = 209183
    '        Dim success1 As Boolean = ExtractAllPdfs(startno, endno)
    '        Dim success2 As Boolean = MoveAllPDFs()
    '    End Sub

    '    Private Sub InsertPostpostCommands()
    '        Const startno As Integer = 206852
    '        Const endno As Integer = 209183
    '        Dim dictPlants As Dictionary(Of Integer, String) = GetPlantsOfEachBatch(startno, endno)
    '        Dim listCommands As List(Of String) = MakePostpostCommands(startno, endno, dictPlants)
    '        Dim success As Boolean = ExecutePostpostCommands(listCommands)
    '    End Sub

    '    Private Function ExtractAllPdfs(startno As Integer, endno As Integer) As Boolean
    '        Const ziplocation As String = "\\upfnasigma1\sndata\nc"
    '        Const reportlocation As String = "\\upfnasigma1\sndata\ereport"
    '        DeleteDataFolder(reportlocation)
    '        For cur As Integer = startno To endno
    '            Dim sourcefilename As String = String.Format("{0}\{1}.zip", ziplocation, cur)
    '            Dim fileexists As Boolean = File.Exists(sourcefilename)
    '            If fileexists Then
    '                ZipFile.ExtractToDirectory(sourcefilename, reportlocation)
    '            End If
    '            ' delete everything that's not B
    '            Dim bfiles As String() = Directory.GetFiles("\\upfnasigma1\sndata\ereport\Data\Report", "*.txt")
    '            For Each file1 As String In bfiles
    '                File.Delete(file1)
    '            Next
    '        Next
    '        Return True
    '    End Function

    '    Private Function DeleteDataFolder(reportlocation As String) As Boolean
    '        Dim str As String = String.Format("{0}\Data", reportlocation)
    '        Directory.Delete(str, True)
    '        Return True
    '    End Function

    '    Private Function MoveAllPDFs() As Boolean
    '        Const reportlocation As String = "\\upfnasigma1\sndata\ereport"
    '        Dim bfiles As String() = Directory.GetFiles("\\upfnasigma1\sndata\ereport\Data\Report", "B*")
    '        For Each file1 As String In bfiles
    '            Dim shortfilename As String = file1.Replace(reportlocation, "")
    '            shortfilename = shortfilename.Replace("\Data\Report\", "")
    '            File.Copy(file1, reportlocation & "\" & shortfilename)
    '        Next
    '        Return True
    '    End Function

    '    Private Function GetPlantsOfEachBatch(startno As Integer, endno As Integer) As Dictionary(Of Integer, String)
    '        Dim plantstotest As String() = {"30", "20", "10"}
    '        Dim listplantstotest As List(Of String) = plantstotest.ToList()
    '        Dim sSqlForm As String = "select count(*) as count from [SNDBase-{0}].dbo.PartArchive where data5 = '{1}'"
    '        Dim connstr As String = My.Settings.connSigma
    '        Dim ret As Dictionary(Of Integer, String) = New Dictionary(Of Integer, String)()
    '        For cur As Integer = startno To endno
    '            Dim added As Boolean = False
    '            For Each plant As String In listplantstotest
    '                Dim sSql As String = String.Format(sSqlForm, plant, cur)
    '                Dim result1 As DataTable = anonQuery(connstr, sSql)
    '                Dim num As Integer = result1.Rows(0)!count
    '                If num > 0 Then
    '                    ret.Add(cur, plant)
    '                    added = True
    '                    Exit For
    '                End If
    '            Next
    '            If Not added Then
    '                Console.WriteLine("no plant found for batch " & cur)
    '                ret.Add(cur, "")
    '            End If
    '        Next
    '        Return ret
    '    End Function

    '    ''' <summary>
    '    ''' makes the postpost insert commands. separated into a list query strings
    '    ''' </summary>
    '    ''' <param name="startno"></param>
    '    ''' <param name="endno"></param>
    '    ''' <param name="dictplants"></param>
    '    ''' <returns></returns>
    '    Private Function MakePostpostCommands(startno As Integer, endno As Integer, dictplants As Dictionary(Of Integer, String)) As List(Of String)
    '        Const maxinsert As Integer = 400 ' the maximum number of inserts per query - so it doesnt timeout
    '        Dim numinserts As Integer = endno - startno + 1 ' total number of things to be inserted
    '        Dim numqueries As Integer = numinserts \ maxinsert + 1 ' number of queries
    '        Dim cur As Integer = startno
    '        Dim ret As List(Of String) = New List(Of String)()
    '        For numquery As Integer = 0 To numqueries - 1
    '            Dim sBuild As StringBuilder = New StringBuilder("")
    '            ' query header
    '            sBuild.AppendLine("insert into [Simtrans].[dbo].[TransAct] ")
    '            sBuild.AppendLine("(TransType, District, [Filename], StringData1, StringData2, StringData3, StringData5) ")
    '            sBuild.AppendLine("values ")
    '            ' form inner for loop
    '            Dim max As Integer
    '            If numquery <> numqueries - 1 Then
    '                max = maxinsert - 1
    '            Else ' last query
    '                max = numinserts Mod maxinsert - 1
    '            End If
    '            For insert As Integer = 0 To max
    '                Dim plant As String = dictplants(cur)
    '                If plant <> "" Then
    '                    Dim stringdata1 As String = String.Format("{0}-{1}", plant, cur)
    '                    Dim line1 As String = String.Format("('SN73', {0}, 'C:\Program Files\United Plastic Fabricating\PostPostSigmaSetup\PostPostSigmaX.exe', '{1}', 'UPF\Cbaumgartner', '192.168.3.149', CURRENT_TIMESTAMP)", plant, stringdata1)
    '                    sBuild.Append(line1)
    '                End If
    '                ' possibly add the commas
    '                If insert = max Or plant = "" Then
    '                    If insert = max And plant = "" Then
    '                        ' bad problems
    '                        Dim needOverride As Boolean = True
    '                        Console.WriteLine("need override")
    '                        Console.ReadKey()
    '                    End If
    '                    sBuild.AppendLine("")
    '                Else
    '                    sBuild.AppendLine(", ")
    '                End If

    '                cur = cur + 1
    '            Next
    '            Dim sSql As String = sBuild.ToString()
    '            ret.Add(sSql)
    '        Next
    '        Return ret
    '    End Function

    '    Private Function ExecutePostpostCommands(listCommands As List(Of String)) As Boolean
    '        Dim connstr As String = My.Settings.connSigma
    '        For Each command As String In listCommands
    '            Dim rows As Integer = anonNonquery(connstr, command)
    '            Dim x = rows
    '        Next
    '        Return True
    '    End Function

    '#End Region

    '    Private Sub FixRemnantBatchings()
    '        ' first, get a list of all the batchings that are VALID (senttoprintpackman, more recent than date in july)
    '        ' get that list
    '        ' that is the in string\
    '        ' get a list of all allocated remnants that are not allocated to one of those batches. these are bad
    '        ' todo: fix them
    '        Dim sconn As String = My.Settings.connTT
    '        Dim sSql As String = "
    'select helpingdata from tblqueueauto
    'where status = 'Sent2printpackman' and logtimestamp > '07/11/2023 01:00:00'
    '"
    '        Dim result1 As DataTable = anonQuery(sconn, sSql)
    '        Dim listBatchesValid As List(Of Integer) = GetListOfBatchesFromQARows(result1)
    '        Dim sBatchstring As String = CreateInStringFromBatches(listBatchesValid)
    '        sSql = String.Format("
    'select * from tblremnantlibrary where status = 'allocated' and batchuse not in {0}
    '", sBatchstring)
    '        Dim result2 As DataTable = anonQuery(sconn, sSql)

    '    End Sub

    '#Region "Trigger MyBIIntegration"
    '    Private Sub TriggerAcuApi()
    '        MyBIIntegration.Program.GetProductionOrder()
    '    End Sub
    '#End Region

    '#Region "Scan WelderMaintData Into DB Table"
    '    Private Sub ScanWelderMaintIntoDB()
    '        Dim guntable As List(Of List(Of String)) = CreateGunTable()
    '        ScanExcelIntoDBTable(guntable)
    '    End Sub

    '    Private Function CreateGunTable() As List(Of List(Of String))
    '        ' initialize table
    '        Dim ret As List(Of List(Of String)) = New List(Of List(Of String))
    '        ' initialize prodline
    '        Dim curprodline As String
    '        ' get the file open
    '        Dim filename As String = "C:\\Users\\cbaumgartner\\downloads\\gun_stations.csv"
    '        Dim enum1 As IEnumerable(Of String) = File.ReadLines(filename)
    '        For Each line1 As String In enum1
    '            If line1.Trim() = "" Then ' skip empty lines
    '                Continue For
    '            End If
    '            If line1.StartsWith("Line") Then ' skip the first line
    '                Continue For
    '            End If
    '            Dim sep As Char() = {","c}
    '            Dim line1objs = line1.Split(sep)
    '            ' add the line
    '            Dim listline As List(Of String) = New List(Of String)
    '            For i As Integer = 0 To 3
    '                Dim obj1 = line1objs(i)
    '                If i = 0 Then
    '                    If obj1 <> "" Then
    '                        curprodline = obj1
    '                    Else
    '                        obj1 = curprodline
    '                    End If
    '                End If
    '                listline.Add(obj1)
    '            Next
    '            If listline(2).Trim() = "" Then
    '                Continue For ' skip any lines that do not have a serial number
    '            End If
    '            ret.Add(listline)
    '        Next
    '        Return ret
    '    End Function
    '    Private Sub ScanExcelIntoDBTable(guntable As List(Of List(Of String)))
    '        ' get the file open
    '        Dim filename As String = "C:\\Users\\cbaumgartner\\downloads\\weldgunmaint3.csv"
    '        Dim enum1 As IEnumerable(Of String) = File.ReadLines(filename)
    '        ' start the query
    '        Dim buildheader As String = "
    'insert into [TankTrak].[dbo].[WeldGunMaint] 
    '(TaskName, AssetName, AssetParents, Type, Description, CompletionNotes, LocationName, AssignedTo, CompletedBy,
    'StartedBy, CreatedDate, DueDate, StartDate, CompletedDate, LastEdited, PriorityLevel, FinalColor, CompletionTimeInHours,
    'DowntimeInMinutes, EstimatedTimeInhours, TotalPartsCost, TotalLaborCost, TotalInvoiceCost, TotalCosts, Station, Line, Plant)
    'values
    '"
    '        Dim sBuild As StringBuilder = New StringBuilder("")
    '        sBuild.AppendLine(buildheader)
    '        ' iterate the lines
    '        Dim count1 As Integer = 0
    '        For Each line1 As String In enum1
    '            If line1.Trim() = "" Then ' skip empty lines
    '                Continue For
    '            End If
    '            If line1.StartsWith("Task Name") Then ' skip the first line
    '                Continue For
    '            End If
    '            count1 += 1
    '            Dim sep As Char() = {","c}
    '            Dim line1objs = line1.Split(sep)
    '            ' we have our objects for the first line. put them in query
    '            If count1 = 1 Then
    '                sBuild.Append("(")
    '            Else
    '                sBuild.Append(",(")
    '            End If
    '            For i As Integer = 0 To 16
    '                Dim curobj As String = line1objs(i)
    '                Dim item = PrepStringForInsert(curobj, 254)
    '                sBuild.AppendFormat("'{0}', {1}", item, vbCrLf)
    '            Next
    '            For i As Integer = 17 To 23
    '                Dim curobj As String = line1objs(i)
    '                Dim item As Decimal = Decimal.Parse(curobj)
    '                sBuild.AppendFormat("{0}, {1}", item, vbCrLf)
    '            Next
    '            'For i As Integer = 23 To 23
    '            '    Dim curobj As String = line1objs(i)
    '            '    Dim item As Decimal = Decimal.Parse(curobj)
    '            '    sBuild.AppendFormat("{0}) {1}{1}", item, vbCrLf)
    '            'Next
    '            ' get the station
    '            Dim stationdata = SearchGuntable(guntable, line1objs(1))
    '            sBuild.AppendFormat("'{0}', '{1}', '{2}') {3}{3}", stationdata(1), stationdata(0), stationdata(2), vbCrLf)


    '        Next
    '        'debug
    '        Dim sSql = sBuild.ToString
    '        Dim rows = SQL_Functions1.anonNonquery(SQL_Functions1.TankTrakConnectionString, sSql)
    '    End Sub

    '    Private Function SearchGuntable(guntable, serial)
    '        Dim ret As List(Of String) = New List(Of String)
    '        For Each line1 As List(Of String) In guntable
    '            If serial.contains(line1(2)) Then
    '                ret.Add(line1(0))
    '                ret.Add("station " + line1(1))
    '                ret.Add(line1(3))
    '                Return ret
    '            End If
    '        Next
    '        ' if no match
    '        ret.Add("")
    '        ret.Add("")
    '        ret.Add("")
    '        Return ret
    '    End Function

    '    '    "CREATE TABLE WeldGunMaint (
    '    '	ID int IDENTITY(1,1) PRIMARY KEY,
    '    '	TaskName varchar(255),
    '    '	AssetName varchar(255),
    '    '	AssetParents varchar(255),
    '    '	Type varchar(255),
    '    '	Description varchar(255),
    '    '	CompletionNotes varchar(255),
    '    '	LocationName varchar(255),
    '    '	AssignedTo varchar(255),
    '    '	CompletedBy varchar(255),
    '    '	StartedBy varchar(255),
    '    '	CreatedDate datetime,
    '    '	DueDate datetime,
    '    '	StartDate datetime,
    '    '	CompletedDate datetime,
    '    '	LastEdited datetime,
    '    '	PriorityLevel varchar(255),
    '    '	FinalColor varchar(255),
    '    '	CompletionTimeInHours decimal,
    '    '	DowntimeInMinutes decimal,
    '    '	EstimatedTimeInhours decimal,
    '    '	TotalPartsCost decimal,
    '    '	TotalLaborCost decimal,
    '    '	TotalInvoiceCost decimal,
    '    '	TotalCosts decimal,
    '    '	Station varchar(255),
    '    '	Line varchar(255),
    '    '	Plant varchar(255)
    '    '	)

    '    'select *
    '    'from WeldGunmaint

    '    'drop table weldgunmaint"
    '#End Region

    '#Region "BunkListProgramNameInsert"
    '    Private Function BunkListProgramNameInsert()
    '        Dim startdate As String = "2026-03-01"
    '        ' get data in the bunk list from that date moving forward
    '        ' start by going by each bunk list
    '        Dim ssql As String = "
    'select distinct iqueueid 
    'from tblqueueautobunklist
    'where logtimestamp > '{0}'
    'and sigmaprogname is null
    '"
    '        ssql = String.Format(ssql, startdate)
    '        Dim result1 As DataTable = SQL_Functions1.anonQuery(SQL_Functions1.TankTrakConnectionString, ssql)
    '        For Each row1 As DataRow In result1.Rows
    '            Dim raw = row1!iqueueid
    '            'Console.WriteLine(raw)
    '            Dim iqueueid As Integer = row1!iqueueid
    '            BunkListInsertActOnIqueueID(iqueueid)
    '        Next
    '    End Function

    '    Private Function BunkListInsertActOnIqueueID(iqueueid As Integer)
    '        Console.WriteLine(iqueueid)
    '        Dim ssql As String = "
    'select distinct ibatchno
    'from tblqueueautobunklist
    'where iqueueid = {0}
    '"
    '        ssql = String.Format(ssql, iqueueid)
    '        Dim result2 As DataTable = SQL_Functions1.anonQuery(SQL_Functions1.TankTrakConnectionString, ssql)
    '        For Each row1 As DataRow In result2.Rows
    '            Dim ibatchno As Integer = row1!ibatchno
    '            BunkListInsertActOnIbatchno(ibatchno)
    '        Next
    '    End Function

    '    Private Function BunkListInsertActOnIbatchno(ibatchno As Integer)
    '        Dim ssql As String = "
    'select distinct smatthick
    'from tblqueueautobunklist
    'where ibatchno = {0}"
    '        ssql = String.Format(ssql, ibatchno)
    '        Dim result3 As DataTable = SQL_Functions1.anonQuery(SQL_Functions1.TankTrakConnectionString, ssql)
    '        For Each row1 As DataRow In result3.Rows
    '            Dim smatthick As String = row1!smatthick
    '            ' get the material and thickness
    '            Dim sthick As String = smatthick.Substring(0, 4)
    '            Dim smat As String = smatthick.Substring(4)
    '            Dim ithick As Integer = Integer.Parse(sthick)
    '            Dim dthick As Decimal = CDec(ithick) / 1000.0
    '            'BunkListInsertActOnIbatchno(ibatchno)
    '            FindPrognameLookups(ibatchno, dthick, smat, smatthick)
    '        Next
    '    End Function

    '    Private Function FindPrognameLookups(ibatchno As Integer, dthick As Decimal, smat As String, smatthick As String)
    '        ' first, find the tblqueueautobunklist rows that are this.
    '        ' then find the partarchive rows that are this. 
    '        ' order them. bunk list by iorder. partarchive by programname. 
    '        ' check that there are the same number of rows. 
    '        ' link them. insert into bunk list
    '        Dim ssql1 As String = "
    'select *
    'from tblqueueautobunklist
    'where ibatchno = {0}
    'and smatthick = '{1}'
    'order by iorder
    '"
    '        ssql1 = String.Format(ssql1, ibatchno, smatthick)
    '        Dim result1 As DataTable = SQL_Functions1.anonQuery(SQL_Functions1.TankTrakConnectionString, ssql1)
    '        Dim rowcount1 As Integer = result1.Rows.Count
    '        If rowcount1 = 0 Then
    '            Console.WriteLine("error 0 rows found")
    '            Return ""
    '        End If

    '        Dim plant As Integer
    '        Dim result2fl As DataTable
    '        Dim ssql2 As String = "
    'select distinct programname
    'from [UPFNASIGMA1\SIGMANEST].[SNDBase-{0}].[dbo].[PartArchive]
    'where data5 = {1}
    'and material = '{2}'
    'and thickness = {3}
    'order by programname
    '"
    '        Dim ssql2wi = String.Format(ssql2, 30, ibatchno, smat, dthick)
    '        Dim result2wi As DataTable = SQL_Functions1.anonQuery(SQL_Functions1.TankTrakConnectionString, ssql2wi)
    '        Dim rowcount2 As Integer = result2wi.Rows.Count
    '        If rowcount2 = 0 Then
    '            ' try florida
    '            Dim ssql2fl = String.Format(ssql2, 20, ibatchno, smat, dthick)
    '            result2fl = SQL_Functions1.anonQuery(SQL_Functions1.TankTrakConnectionString, ssql2fl)
    '            Dim rowcount2fl As Integer = result2fl.Rows.Count
    '            If rowcount2fl > 0 Then
    '                plant = 20
    '            End If
    '        Else
    '            plant = 30
    '        End If
    '        Dim result2 As DataTable
    '        If plant = 30 Then
    '            result2 = result2wi
    '        Else
    '            result2 = result2fl
    '        End If
    '        If result2.Rows.Count <> rowcount1 Then
    '            Console.WriteLine("error row number mismatch")
    '            Return ""
    '        End If

    '        ' match and insert
    '        For i As Integer = 0 To rowcount1 - 1
    '            Dim programname As String = result2.Rows(i)!programname
    '            Dim id As Integer = result1.Rows(i)!ID
    '            Dim ssql3 As String = "
    'update tblqueueautobunklist
    'set sigmaprogname = '{0}'
    'where id = {1}
    '"
    '            ssql3 = String.Format(ssql3, programname, id)
    '            Dim success As Integer = SQL_Functions1.anonNonquery(SQL_Functions1.TankTrakConnectionString, ssql3)
    '        Next

    '    End Function
    '#End Region

#End Region

End Module
