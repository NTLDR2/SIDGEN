Option Strict Off
Option Explicit Off

Imports Microsoft.VisualBasic
Imports System
Imports System.Globalization


Namespace IdTools

    Public Module IdGenerator

        ''' <summary>
        ''' Generates an 8-character ID:
        '''   [2 letters from last name] + [YYMMDD from DOB]
        ''' Example: DOB 12/31/1984, last name "Novikov" -> "NO841231"
        ''' </summary>
        Public Function GenerateId(dobMmDdYyyy As String, lastName As String) As String
            Dim dob As DateTime
            If Not DateTime.TryParseExact(
                dobMmDdYyyy.Trim(),
                "MM/dd/yyyy",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                dob
            ) Then
                Throw New ArgumentException("DOB must be in MM/DD/YYYY format (example: 01/05/1990).", NameOf(dobMmDdYyyy))
            End If

            Dim prefix As String = NormalizeTwoCharPrefix(lastName)
            Dim datePart As String = dob.ToString("yyMMdd", CultureInfo.InvariantCulture)

            Return prefix & datePart
        End Function

        ''' <summary>
        ''' Normalizes the first two characters of a last name to uppercase letters.
        ''' If the last name is shorter than 2 chars, pads with 'X'.
        ''' Non-letter characters become 'X'.
        ''' </summary>
        Private Function NormalizeTwoCharPrefix(lastName As String) As String
            Dim s As String = If(lastName, String.Empty).Trim()

            Dim c1 As Char = If(s.Length >= 1, s(0), "X"c)
            Dim c2 As Char = If(s.Length >= 2, s(1), "X"c)

            c1 = NormalizeLetterOrX(c1)
            c2 = NormalizeLetterOrX(c2)

            Return New String({c1, c2})
        End Function

        Private Function NormalizeLetterOrX(c As Char) As Char
            If Char.IsLetter(c) Then
                Return Char.ToUpperInvariant(c)
            End If
            Return "X"c
        End Function

    End Module

End Namespace

