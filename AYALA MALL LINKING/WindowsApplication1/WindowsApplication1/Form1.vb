Imports System.Data.SqlClient

Public Class Form1

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim Start_Date1 As Date = DateTimePicker1.Value
        Dim End_Date1 As Date = DateTimePicker2.Value
        Dim Start_Date As String = Start_Date1.ToString("MMdd")
        If (Not System.IO.Directory.Exists("C:\Ayala\" + Date.Now.Year.ToString() + "\")) Then
            System.IO.Directory.CreateDirectory("C:\Ayala\" + Date.Now.Year.ToString() + "\")
        End If
        'create a folder on c:\Ayala getting the current year'

        'LOOP START'
        Do While Start_Date1 <= End_Date1
            Dim sourceFile As String = "C:\HPSetup\2XU0708.dbf"
            Dim destinationFile As String = "C:\Ayala\" + Date.Now.Year.ToString() + "\AYA" + Start_Date1.ToString("MMdd") + ".dbf"
            Dim sourceFile1 As String = "C:\HPSetup\2XU0708H.dbf"
            Dim destinationFile1 As String = "C:\Ayala\" + Date.Now.Year.ToString() + "\AYA" + Start_Date1.ToString("MMdd") + "H.dbf"
            System.IO.File.Copy(sourceFile, destinationFile)
            System.IO.File.Copy(sourceFile1, destinationFile1)
            Start_Date1 = Start_Date1.AddDays(1)
        Loop
        'LOOP END'
        'exec p_extract_text'
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        Dim Start_Date1 As Date = DateTimePicker1.Value
        Dim End_Date1 As Date = DateTimePicker2.Value
        'LOOP START'
        Do While Start_Date1 <= End_Date1
            Dim sqlConnection1 As New SqlConnection("Data Source=ICS-IVEND3100;Initial Catalog=TRAINING;User ID=sa;Password=Icspass.1")
            Dim cmd As New SqlCommand
            Dim rowsAffected As Integer
            cmd.Parameters.Clear()
            cmd.Parameters.AddWithValue("fnameMAIN", Start_Date1)
            cmd.CommandText = "p_bt_main_insert_daily"
            cmd.CommandType = CommandType.StoredProcedure
            cmd.Connection = sqlConnection1
            sqlConnection1.Open()
            rowsAffected = cmd.ExecuteNonQuery()
            sqlConnection1.Close()
            Start_Date1 = Start_Date1.AddDays(1)
        Loop
        'LOOP END'
    End Sub

    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
        Dim Start_Date1 As Date = DateTimePicker1.Value
        Dim End_Date1 As Date = DateTimePicker2.Value
        'LOOP START'
        Do While Start_Date1 <= End_Date1
            Dim sqlConnection1 As New SqlConnection("Data Source=ICS-IVEND3100;Initial Catalog=TRAINING;User ID=sa;Password=Icspass.1")
            Dim cmd As New SqlCommand
            Dim rowsAffected As Integer
            cmd.Parameters.Clear()
            cmd.Parameters.AddWithValue("fnameMAIN_H", Start_Date1)
            cmd.CommandText = "p_bt_main_insert_hourly"
            cmd.CommandType = CommandType.StoredProcedure
            cmd.Connection = sqlConnection1
            sqlConnection1.Open()
            rowsAffected = cmd.ExecuteNonQuery()
            sqlConnection1.Close()
            Start_Date1 = Start_Date1.AddDays(1)
        Loop
        'LOOP END'
        MsgBox("SUCCESS")
    End Sub

    Private Sub Label4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub
End Class
