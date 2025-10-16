Imports System.IO.Ports

Public Class SerialPortForm
    Public data(1) As Byte
    Public timerState As Integer
    Sub Connect()
        SerialPort1.Close()
        SerialPort1.BaudRate = 115200
        SerialPort1.Parity = Parity.None
        SerialPort1.StopBits = StopBits.One
        SerialPort1.DataBits = 8
        SerialPort1.PortName = "COM4"

        SerialPort1.Open()

    End Sub

    Sub Read()
        Dim data(SerialPort1.BytesToRead) As Byte
        SerialPort1.Read(data, 0, SerialPort1.BytesToRead) 'read bytes from
        For i = 0 To UBound(data)
            Console.WriteLine(Chr(data(i)))
        Next
    End Sub
    Sub Write()
        Dim data(0) As Byte 'put bytes into array
        data(0) = &B11110000 'actual data as byte
        SerialPort1.Write(data, 0, 1)
    End Sub

    Sub Display()
        Dim data(1) As Byte 'put bytes into array
        data(0) = &H20
        data(1) = &B10101010 'actual data as byte
        SerialPort1.Write(data, 0, 2)
    End Sub
    Private Sub SerialPortForm_Click(sender As Object, e As EventArgs) Handles Me.Click
        Connect()
        Write()
        Display()
        Read()
    End Sub

    Private Sub SerialPort1_DataReceived(sender As Object, e As SerialDataReceivedEventArgs) Handles SerialPort1.DataReceived
        Dim bytes As Integer
        bytes = SerialPort1.BytesToRead
        Try
            Console.WriteLine(SerialPort1.BytesToRead)
        Catch ex As Exception
            Console.WriteLine("OOPS")
        End Try

    End Sub

    Private Sub ExitButton_Click(sender As Object, e As EventArgs) Handles ExitButton.Click
        SerialPort1.Close()
        Me.Close()
    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        Connect()
        data(0) = &H20
        Select Case timerState
            Case 1 : data(1) = &B1
            Case 2 : data(1) = &B10
            Case 3 : data(1) = &B100
            Case 4 : data(1) = &B1000
            Case 5 : data(1) = &B10000
            Case 6 : data(1) = &B100000
            Case 7 : data(1) = &B1000000
            Case 8 : data(1) = &B10000000
        End Select

        timerState += 1
        If timerState > 8 Then timerState = 1

        SerialPort1.Write(data, 0, 2)
    End Sub
End Class
