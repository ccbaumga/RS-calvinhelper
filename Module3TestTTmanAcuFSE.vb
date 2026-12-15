Imports System.Text

Module Module3TestTTmanAcuFSE

#Region "Update Acu Field Service Equipment"

    '''' <summary>
    '''' a large scale timer that decides when to run UpdateAcuFieldServiceEquipment(). 
    '''' if the hour is 6 and it hasnt yet run, call UpdateAcuFieldServiceEquipment().
    '''' </summary>
    'Private Sub CheckUpdateAcuFieldServiceEquipment()
    '    Dim currentHour As Integer = Now.Hour
    '    If currentHour = 2 Then
    '        ' ensure that when 6:00 hits, UpdateAcuFSEHasRanToday will be false
    '        ' either because it is false on startup, or because it was reset to false at 2am
    '        UpdateAcuFSEHasRanToday = False
    '    End If
    '    If currentHour = 6 Then
    '        If UpdateAcuFSEHasRanToday = False Then
    '            UpdateAcuFieldServiceEquipment()
    '        End If
    '        UpdateAcuFSEHasRanToday = True ' only run once
    '    End If
    'End Sub

    ''' <summary>
    ''' this function maintains the list of tanks in the acumatica field service module equipment list by adding in any tanks that are in Sales Orders list but not in the Equipment list. 
    ''' </summary>
    Public Sub UpdateAcuFieldServiceEquipment()
        Console.WriteLine("Checking for UpdateAcuFieldServiceEquipment()...")
        ' check to see whether there are job/serial numbers that are in upfviewacujobs as completed but not in fsequipment
        Dim sSql1 As String = "
select jobnbr as jobnumber, jobnbr as SERIAL, shippeddate as DATEMAN, descr as TANKSIZE, baccountid as OEM, 99 as WARRTERMS
from upfacusql.acumaticadb.dbo.upfviewacujobs vaj
where ordertype = 'so'
and status ='C'
and vaj.jobnbr not in 
(
	select serialnumber
	from upfacusql.acumaticadb.dbo.FSEquipment
	where companyid = 3
)
order by shipdate desc
"
        'select jobnbr as jobnumber, jobnbr as serial, shippeddate as dateman, descr as tanksize, baccountid as oem, 99 as warrterms
        'from upfviewacujobs vaj
        'where ordertype = 'so'
        'and status ='C'
        'and vaj.jobnbr not in 
        '(
        '	select serialnumber
        '	from FSEquipment
        '	where companyid = 3
        ')
        '--and ProdAreaID <> 8
        'and descr not like '%tower%'
        'and descr not like '%service%'
        'and descr not like '%replace%'

        Dim result1 As DataTable = SQL_Functions1.anonQueryLongTimeout(SQL_Functions1.TankTrakConnectionString, sSql1, 900)
        If result1.Rows.Count = 0 Then
            Console.WriteLine("0 Rows (No tanks to add to Equipment list). ")
            Return
        End If

        Dim smsg As String = String.Format("Found {0} tanks to add. ", result1.Rows.Count)
        Console.WriteLine(smsg)

        GetAutoSerialID()

        For Each row1 As DataRow In result1.Rows
            ProcessFSErow(row1)
        Next

    End Sub

    Private autoserialid As Integer

    Private Sub GetAutoSerialID()
        Dim ssql As String = "
select max(refnbr) as refnbr
from FSEquipment
where companyid = 3
and refnbr like 'SMEAUTO%'
"
        Dim result1 As DataTable = SQL_Functions1.anonQuery(SQL_Functions1.AcumaticaDBConnectionString, ssql)
        Dim sme As String = result1.Rows(0)!refnbr
        sme = sme.Substring(7)
        Dim ret As Integer = Integer.Parse(sme)
        autoserialid = ret + 1
        Return
    End Sub

    ''' <summary>
    ''' collects all the pertinent data for the order
    ''' </summary>
    Private Sub ProcessFSErow(row1 As DataRow)
        ' select SERIAL, ORDERNO, DATEMAN, DRANO, TANKSIZE, OEM, WARRTERMS, CURRACCOUNTID
        ' select jobnbr as jobnumber, jobnbr as SERIAL, shippeddate as DATEMAN, descr as TANKSIZE, baccountid as OEM, 99 as WARRTERMS

        ' first, see if it contains any of the kill words
        Dim sDescr As String = row1!TANKSIZE
        sDescr = sDescr.ToLower()
        Dim listkillwords As List(Of String) = New List(Of String)({"tower", "service", "replace"})
        For Each killword As String In listkillwords
            If sDescr.Contains(killword) Then
                Dim smsg As String = String.Format("Skipping {0} for killword. ", sDescr)
                Console.WriteLine(smsg)
                Return ' skip
            End If
        Next

        'next, find the drawing number
        Dim jobnbr = row1!jobnumber
        Dim ssql = "
select dp.parentjobno, dp.dwgid, di.dwgno, di.rev
from tblDrawingParents dp
left join tbldrawinginfo di on di.DwgID = dp.DwgID
where parentjobno = '{0}'
"
        ssql = String.Format(ssql, jobnbr)
        Dim result2 As DataTable = SQL_Functions1.anonQuery(SQL_Functions1.TankTrakConnectionString, ssql)
        If result2.Rows.Count = 0 Then
            Dim smsg As String = String.Format("Skipping {0} for null dwgno. ", sDescr)
            Console.WriteLine(smsg)
            Return ' skip
        End If
        Dim dwgnoraw = result2.Rows(0)!dwgno
        Dim revraw = result2.Rows(0)!rev
        If IsDBNull(dwgnoraw) Then
            Dim smsg As String = String.Format("Skipping {0} for null dwgno. ", sDescr)
            Console.WriteLine(smsg)
            Return ' skip
        End If
        Dim dwgno As String = dwgnoraw
        dwgno = dwgno.Trim()
        If dwgno = "" Then
            Dim smsg As String = String.Format("Skipping {0} for null dwgno. ", sDescr)
            Console.WriteLine(smsg)
            Return ' skip
        End If
        If Not IsDBNull(revraw) Then
            Dim rev As String = revraw
            rev = rev.Trim()
            dwgno = dwgno + rev
        End If

        ' constants for the max length of string inserts
        Const maxSerialRef As Integer = 12 ' refnbr insert is 15 (-3 for SME)
        Const maxSerial As Integer = 60
        Const maxOrderno As Integer = 20 ' tagnbr
        Const maxDrano As Integer = 30 ' registration nbr
        Const maxDescr As Integer = 255

        ' write sql statement header
        Dim sBuild As StringBuilder = New StringBuilder("")
        sBuild.AppendLine("Insert into [AcumaticaDB].[dbo].[FSEquipment] ")
        sBuild.AppendLine("(refnbr, serialnumber, descr, RegistrationNbr, tagnbr, salesdate, CpnyWarrantyValue, CpnyWarrantyType, CpnyWarrantyEndDate, ")
        sBuild.AppendLine("ownerid, customerid, LocationType, CustomerLocationID, OwnerType, Status, EquipmentTypeID, IsVehicle, RequireMaintenance, ResourceEquipment, ")
        sBuild.AppendLine("companyid, axles, FuelTank1, FuelTank2, GrossVehicleWeight, MaxMiles, PurchAmount, SourceType, SubItemID, TareWeight, VendorWarrantyType, WeightCapacity, ")
        sBuild.AppendLine("CreatedByID, CreatedByScreenID, CreatedDateTime, LastModifiedByID, LastModifiedByScreenID, LastModifiedDateTime, ")
        sBuild.AppendLine("NoteID, DeletedDatabaseRecord) ")
        sBuild.AppendLine("values ")

        ' get serial and refnbr
        Dim serial As String = row1!SERIAL
        serial = PrepStringForInsert(serial, maxSerial)
        Dim serialShort As String = ""
        If serial.Length > maxSerialRef Then
            serialShort = String.Format("AUTO{0:0000000}", autoserialid) ' 7 digit auto ids
            autoserialid += 1
        Else
            serialShort = serial
        End If
        Dim refnbr As String = String.Format("SME{0}", serialShort)
        'serial -> orderno -> tagnbr
        Dim orderno As String = PrepStringForInsert(serial, maxOrderno)
        ' drano -> registration nbr
        Dim drano As String = PrepStringForInsert(dwgno, maxDrano)
        ' tanksize -> descr
        Dim tanksize As String = PrepStringForInsert(sDescr, maxDescr)
        ' dateman -> salesdate
        Dim row1raw = row1!DATEMAN
        Dim dateman As Date
        If IsDBNull(row1raw) Then
            dateman = Date.Parse("01-01-1990 00:00:00.000")
        Else
            If TypeOf (row1raw) Is Date Then
                dateman = row1raw
            ElseIf TypeOf (row1raw) Is String Then
                dateman = Date.Parse(row1raw)
            End If
        End If
        Dim datemanstr As String = dateman.ToString()
        ' warrterms -> cpnywarrantyvalue, cpnywarrantytype, cpnywarrtyenddate
        Dim listwarrantydata As List(Of String) = New List(Of String)
        listwarrantydata.Add(99)
        listwarrantydata.Add("'Y'")
        Dim newdate2 As Date = dateman.AddYears(99)
        Dim datestr2 As String = newdate2.ToString()
        datestr2 = String.Format("'{0}'", datestr2)
        listwarrantydata.Add(datestr2)
        ' oem -> Baccountid, deflocationid
        Dim sSql3 As String = String.Format("select AcctName, BAccountID, DefLocationID from BAccount where companyid = {1} and type = 'CU' and baccountid = {0}", row1!OEM, 3)
        Dim connstr As String = SQL_Functions1.AcumaticaDBConnectionString
        Dim result3 As DataTable = SQL_Functions1.anonQuery(connstr, sSql3)
        Dim newentry As List(Of String) = New List(Of String)
        If result3.Rows.Count = 1 Then ' found match
            Dim acctname As String = result3.Rows(0)!AcctName
            Dim baccountid As String = result3.Rows(0)!BAccountID
            Dim deflocationid As String = result3.Rows(0)!DefLocationID
            newentry.Add("'" + acctname + "'")
            newentry.Add(baccountid)
            newentry.Add(deflocationid)
        Else
            newentry.Add("''")
            newentry.Add("9728") ' defunct's baccountid
            newentry.Add("12211") ' defunct's location id thing
        End If
        Dim listCustomerData As List(Of String) = newentry

        sBuild.AppendLine("")
        sBuild.AppendFormat("('{1}', '{2}', '{3}', '{4}', '{5}', {0}", vbCrLf, refnbr, serial, tanksize, drano, orderno)
        sBuild.AppendFormat("'{1}', {2}, {3}, {4}, {0}", vbCrLf, datemanstr, listwarrantydata(0), listwarrantydata(1), listwarrantydata(2))
        sBuild.AppendFormat("{1}, {1}, 'CU', {2}, 'TP', 'A', 13, 0, 1, 0, {0}", vbCrLf, listCustomerData(1), listCustomerData(2))
        sBuild.AppendFormat("{1}, 0, 0.0, 0.0, 0.0, 0.0, 0.0, 'SME', 125, 0.0, 'M', 0.0, {0}", vbCrLf, 3)
        sBuild.AppendLine("'C8F11D39-0D16-4CE4-9392-3FBBF5882CD4', 'FS205000', CURRENT_TIMESTAMP, ")
        sBuild.AppendLine("'C8F11D39-0D16-4CE4-9392-3FBBF5882CD4', 'FS205000', CURRENT_TIMESTAMP, ")
        sBuild.AppendLine("NEWID(), 0)")

        Dim sSql4 As String = sBuild.ToString()
        Dim count4 As Integer = SQL_Functions1.anonNonquery(SQL_Functions1.AcumaticaDBConnectionString, sSql4)
        Dim pause = 1
    End Sub

    Private Function PrepStringForInsert(str As String, maxlength As Integer) As String
        str = str.Trim()
        If str.Length > maxlength Then
            str = str.Substring(0, maxlength)
        End If
        str = str.Replace("'", "''")
        Return str
    End Function

#End Region

End Module
