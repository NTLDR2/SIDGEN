Option Strict Off
Option Explicit Off

' IdDecoder.vb
' Decodes and validates 8-digit numeric ID: CCCYYYYD
' CCC -> exact two letters A-Z
' YYYY -> integer birth year
' D -> Luhn check digit validation

Public NotInheritable Class IdDecoder
    Private Sub New()
        ' Prevent instantiation
    End Sub

    Public Structure DecodedId
        Public LastNameLetters2 As String ' e.g., "NO"
        Public LastNameCode3 As Integer   ' 0..675
        Public BirthYear As Integer       ' YYYY
    End Structure

    Public Shared Function TryDecode(ByVal id As String, ByRef decoded As DecodedId) As Boolean
        decoded = New DecodedId()

        If id Is Nothing Then Return False
        id = id.Trim()

        If id.Length <> 8 Then Return False
        If Not IsAllDigits(id) Then Return False

        Dim body7 As String = id.Substring(0, 7)
        Dim actualCheck As Integer = AscW(id.Chars(7)) - AscW("0"c)
        Dim expectedCheck As Integer = ComputeLuhnCheckDigit(body7)

        If actualCheck <> expectedCheck Then Return False

        Dim cccStr As String = body7.Substring(0, 3)
        Dim yyyyStr As String = body7.Substring(3, 4)

        Dim code As Integer
        Dim year As Integer

        If Not Integer.TryParse(cccStr, code) Then Return False
        If Not Integer.TryParse(yyyyStr, year) Then Return False
        If code < 0 OrElse code > 675 Then Return False

        Dim letters2 As String = CodeToLetters(code)

        decoded.LastNameCode3 = code
        decoded.LastNameLetters2 = letters2
        decoded.BirthYear = year

        Return True
    End Function

    Public Shared Function IsValid(ByVal id As String) As Boolean
        Dim d As DecodedId
        Return TryDecode(id, d)
    End Function

    ' --- Helpers ---

    Private Shared Function CodeToLetters(ByVal code As Integer) As String
        Dim n1 As Integer = code \ 26 ' 0..25
        Dim n2 As Integer = code Mod 26 ' 0..25
        Dim c1 As Char = ChrW(AscW("A"c) + n1)
        Dim c2 As Char = ChrW(AscW("A"c) + n2)
        Return New String(New Char() {c1, c2})
    End Function

    Private Shared Function IsAllDigits(ByVal s As String) As Boolean
        Dim i As Integer
        For i = 0 To s.Length - 1
            If Not Char.IsDigit(s.Chars(i)) Then Return False
        Next
        Return True
    End Function

    ' Same Luhn logic as generator (integrated here too)
    Private Shared Function ComputeLuhnCheckDigit(ByVal bodyDigits As String) As Integer
        If bodyDigits Is Nothing OrElse bodyDigits.Length = 0 Then Return -1
        If Not IsAllDigits(bodyDigits) Then Return -1

        Dim sum As Integer = 0
        Dim shouldDouble As Boolean = True

        Dim i As Integer
        For i = bodyDigits.Length - 1 To 0 Step -1
            Dim d As Integer = AscW(bodyDigits.Chars(i)) - AscW("0"c)
            If shouldDouble Then
                d = d * 2
                If d > 9 Then d = d - 9
            End If
            sum += d
            shouldDouble = Not shouldDouble
        Next

        Return (10 - (sum Mod 10)) Mod 10
    End Function

End Class
