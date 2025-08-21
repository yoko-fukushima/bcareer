Imports System.IO
Imports System.Runtime.Serialization.Formatters.Binary

Public Class CopyUtility
    Public Shared Function DeepCopy(Of T)(original As T) As T
        Dim stream As New MemoryStream()
        Try
            ' Create a formatter for serializing in binary format
            Dim formatter As New BinaryFormatter()
            ' Serialize the original instance
            formatter.Serialize(stream, original)
            ' Set the current position of the memory stream to the beginning
            stream.Position = 0L
            ' Deserialize the content of the memory stream
            Return DirectCast(formatter.Deserialize(stream), T)
        Finally
            stream.Close()
        End Try
    End Function
End Class

