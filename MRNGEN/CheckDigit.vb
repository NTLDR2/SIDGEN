Option Strict Off
Option Explicit Off

Imports System
Imports System.Globalization

Namespace IdTools

    Public Module CheckDigit

        ''' <summary>
        ''' Computes a single numeric check digit (0-9) for a 7-character string.
        ''' Uses a simple weighted mod-10 checksum (weights 3,1,3,1,...).
        ''' Letters are mapped A=1..Z=26, digits 0..9 as-is.
        ''' </summary>
        Public Function ComputeCheckDigit7(input7 As String) As Char
            If input7 Is Nothing Then Throw New ArgumentNullException(NameOf(input7))
            Dim s As String = input7.Trim().ToUpperInvariant()
            If s.Length <> 7 Then Throw New ArgumentException("Input must be exactly 7 characters.", NameOf(input7))

            Dim sum As Integer = 0
            Dim weight As Integer = 3

            For i As Integer = 0 To s.Length - 1
                Dim v As Integer = CharValue(s(i))
                sum += v * weight
                weight = If(weight = 3, 1, 3)
            Next

            Dim mod10 As Integer = sum Mod 10
            Dim cd As Integer = (10 - mod10) Mod 10
            Return ChrW(AscW("0"c) + cd)
        End Function

        ''' <summary>
        ''' Validates that the 8th character matches the computed check digit for the first 7.
        ''' </summary>
        Public Function IsValidId8(id8 As String) As Boolean
            If id8 Is Nothing Then Return False
            Dim s As String = id8.Trim().ToUpperInvariant()
            If s.Length <> 8 Then Return False

            Dim first7 As String = s.Substring(0, 7)
            Dim expected As Char = ComputeCheckDigit7(first7)
            Return s(7) = expected
        End Function

        Private Function CharValue(c As Char) As Integer
            If Char.IsDigit(c) Then
                Return AscW(c) - AscW("0"c)
            ElseIf Char.IsLetter(c) Then
                ' A=1 .. Z=26
                Return (AscW(c) - AscW("A"c)) + 1
            Else
                ' For safety; generator should not produce these anyway
                Return 0
            End If
        End Function

    End Module

End Namespace
