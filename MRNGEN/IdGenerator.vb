Option Strict Off
Option Explicit Off

' IdGenerator.vb
' Generates 8-digit numeric ID: CCCYYYYD
' CCC = 000..675 encodes first 2 letters of last name (A..Z)
' YYYY = birth year (4 digits)
' D = Luhn check digit (0..9)

Public NotInheritable Class IdGenerator
    Private Sub New()
        ' Prevent instantiation
    End Sub

    Public Shared Function GenerateId(ByVal lastName As String, ByVal birthYear As Integer) As String
        Return GenerateId(lastName, birthYear.ToString("0000"))
    End Function

    Public Shared Function GenerateId(ByVal lastName As String, ByVal birthYearYYYY As String) As String
        If birthYearYYYY Is Nothing Then Throw New ArgumentNullException("birthYearYYYY")
        birthYearYYYY = birthYearYYYY.Trim()

        If birthYearYYYY.Length <> 4 OrElse Not IsAllDigits(birthYearYYYY) Then
            Throw New ArgumentException("Birth year must be exactly 4 digits (YYYY).", "birthYearYYYY")
        End If

        Dim letters2 As String = ExtractTwoLettersOrPadX(lastName) ' Always 2 letters A-Z
        Dim code As Integer = LettersToCode(letters2(0), letters2(1)) ' 0..675
        Dim ccc As String = code.ToString("000")

        Dim body7 As String = ccc & birthYearYYYY ' 7 digits
        Dim checkDigit As Integer = ComputeLuhnCheckDigit(body7)

        Return body7 & checkDigit.ToString()
    End Function

    ' --- Helpers ---

    Private Shared Function ExtractTwoLettersOrPadX(ByVal s As String) As String
        If s Is Nothing Then s = ""
        s = s.Trim()

        Dim result As String = ""
        Dim i As Integer

        For i = 0 To s.Length - 1
            Dim ch As Char = s.Chars(i)
            If Char.IsLetter(ch) Then
                result &= Char.ToUpperInvariant(ch)
                If result.Length = 2 Then Exit For
            End If
        Next

        While result.Length < 2
            result &= "X"c
        End While

        Return result
    End Function

    Private Shared Function LettersToCode(ByVal c1 As Char, ByVal c2 As Char) As Integer
        Dim n1 As Integer = AscW(c1) - AscW("A"c) ' 0..25
        Dim n2 As Integer = AscW(c2) - AscW("A"c) ' 0..25
        If n1 < 0 OrElse n1 > 25 OrElse n2 < 0 OrElse n2 > 25 Then
            Throw New ArgumentException("Letters must be A-Z.")
        End If
        Return (n1 * 26) + n2
    End Function

    Private Shared Function IsAllDigits(ByVal s As String) As Boolean
        Dim i As Integer
        For i = 0 To s.Length - 1
            If Not Char.IsDigit(s.Chars(i)) Then Return False
        Next
        Return True
    End Function

    ' Luhn check digit for a digits-only body (here, 7 digits)
    Private Shared Function ComputeLuhnCheckDigit(ByVal bodyDigits As String) As Integer
        If bodyDigits Is Nothing OrElse bodyDigits.Length = 0 Then
            Throw New ArgumentException("Body must be non-empty.", "bodyDigits")
        End If
        If Not IsAllDigits(bodyDigits) Then
            Throw New ArgumentException("Body must contain digits only.", "bodyDigits")
        End If

        Dim sum As Integer = 0
        Dim shouldDouble As Boolean = True ' rightmost body digit is doubled first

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
