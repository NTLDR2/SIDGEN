Option Strict Off
Option Explicit Off

Imports Microsoft.VisualBasic
Imports System
Imports System.Globalization

Namespace IdTools

    Public NotInheritable Class DecodedId
        Public ReadOnly Property LastNamePrefix As String
        End Property
        Public ReadOnly Property DateOfBirth As DateTime

        End Property
        Public ReadOnly Property DateOfBirthString As String
            Get
                Return DateOfBirth.ToString("MM/dd/yyyy", CultureInfo.InvariantCulture)
            End Get
        End Property

        Public Sub New(prefix As String, dob As DateTime)
            LastNamePrefix = prefix
            DateOfBirth = dob
        End Sub
    End Class

    Public Module IdDecoder

        ''' <summary>
        ''' Decodes an 8-character ID back into last-name prefix + DOB.
        ''' ID format: [2 chars prefix][YYMMDD]
        '''
        ''' Century resolution:
        ''' - Uses a pivot year (e.g., 2025).
        ''' - Two-digit years <= pivotYear%100 are treated as pivot century (e.g., 20xx),
        '''   otherwise treated as previous century (e.g., 19xx).
        '''
        ''' Example with pivotYear=2025:
        '''   "NO841231" -> prefix "NO", DOB 12/31/1984
        '''   "SM010203" -> prefix "SM", DOB 02/03/2001
        ''' </summary>
        Public Function DecodeId(id8 As String, Optional pivotYear As Integer = -1) As DecodedId
            If id8 Is Nothing Then Throw New ArgumentNullException(NameOf(id8))

            Dim raw As String = id8.Trim()
            If raw.Length <> 8 Then
                Throw New ArgumentException("ID must be exactly 8 characters (format: LL + YYMMDD).", NameOf(id8))
            End If

            Dim prefix As String = raw.Substring(0, 2).ToUpperInvariant()
            Dim datePart As String = raw.Substring(2, 6)

            ' Validate digits
            For Each ch As Char In datePart
                If Not Char.IsDigit(ch) Then
                    Throw New ArgumentException("ID date part must be digits in YYMMDD format.", NameOf(id8))
                End If
            Next

            Dim yy As Integer = Integer.Parse(datePart.Substring(0, 2), CultureInfo.InvariantCulture)
            Dim mm As Integer = Integer.Parse(datePart.Substring(2, 2), CultureInfo.InvariantCulture)
            Dim dd As Integer = Integer.Parse(datePart.Substring(4, 2), CultureInfo.InvariantCulture)

            Dim effectivePivotYear As Integer = If(pivotYear > 0, pivotYear, DateTime.Now.Year)
            Dim fullYear As Integer = InferFourDigitYear(yy, effectivePivotYear)

            Dim dob As DateTime
            Try
                dob = New DateTime(fullYear, mm, dd)
            Catch ex As Exception
                Throw New ArgumentException("ID contains an invalid date (YYMMDD).", NameOf(id8), ex)
            End Try

            Return New DecodedId(prefix, dob)
        End Function

        ''' <summary>
        ''' Converts a two-digit year to a four-digit year using a pivot year.
        ''' Example pivotYear=2025:
        '''   yy=00..25 -> 2000..2025
        '''   yy=26..99 -> 1926..1999
        ''' </summary>
        Private Function InferFourDigitYear(twoDigitYear As Integer, pivotYear As Integer) As Integer
            Dim pivotTwoDigit As Integer = pivotYear Mod 100
            Dim pivotCentury As Integer = pivotYear - pivotTwoDigit

            If twoDigitYear <= pivotTwoDigit Then
                Return pivotCentury + twoDigitYear
            Else
                Return (pivotCentury - 100) + twoDigitYear
            End If
        End Function

    End Module

End Namespace
