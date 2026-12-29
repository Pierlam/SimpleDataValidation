using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleDataValidation;

/// <summary>
/// Build table of error messages for each language. The error messages are stored in a dictionary, where the key is a combination of the language code and the error code, and the value is the corresponding error message. This allows for easy retrieval of error messages based on the current language settings.
/// </summary>
internal class ErrorMessagesTableBuilder
{
    /// <summary>
    /// Build the table of error messages for the specified language.
    /// </summary>
    /// <param name="lang"></param>
    /// <returns></returns>
    public static Dictionary<string, string> Build(string lang)
    {
        // build the table of error messages
        if(lang.Equals("en-GB", StringComparison.InvariantCultureIgnoreCase))
        {
            return Build_en_GB();
        }

        if (lang.Equals("en-US", StringComparison.InvariantCultureIgnoreCase))
        {
            return Build_en_US();
        }

        // french
        if (lang.Equals("fr-FR", StringComparison.InvariantCultureIgnoreCase))
        {
            return Build_fr_FR();
        }

        // spanish
        if (lang.Equals("es-ES", StringComparison.InvariantCultureIgnoreCase))
        {
            return Build_es_ES();
        }

        // german
        if (lang.Equals("de-DE", StringComparison.InvariantCultureIgnoreCase))
        {
            return Build_de_DE();
        }

        // italian
        if (lang.Equals("it-IT", StringComparison.InvariantCultureIgnoreCase))
        {
            return Build_it_IT();
        }

        // chinese
        if (lang.Equals("zh-CN", StringComparison.InvariantCultureIgnoreCase))
        {
            return Build_zh_CN();
        }

        // hindi
        if (lang.Equals("hi-IN", StringComparison.InvariantCultureIgnoreCase))
        {
            return Build_hi_IN();
        }

        // portuguese
        if (lang.Equals("pt-PT", StringComparison.InvariantCultureIgnoreCase))
        {
            return Build_pt_PT();
        }

        // brazilian portuguese
        if (lang.Equals("pt-BR", StringComparison.InvariantCultureIgnoreCase))
        {
            return Build_pt_BR();
        }

        // danish
        if (lang.Equals("da-DK", StringComparison.InvariantCultureIgnoreCase))
        {
            return Build_da_DK();
        }

        // bengali
        if (lang.Equals("bn-BD", StringComparison.InvariantCultureIgnoreCase))
        {
            return Build_bn_BD();
        }

        // dutch
        if (lang.Equals("nl", StringComparison.InvariantCultureIgnoreCase))
        {
            return Build_nl();
        }

        throw new NotImplementedException("Language '"+lang+"' not found in the error message table");
    }

    /// <summary>
    /// en-GB : (English – United Kingdom).
    /// </summary>
    /// <returns></returns>
    static Dictionary<string, string> Build_en_GB()
    {
        string lang = BuildCodeLang("en-GB");
        Dictionary<string, string> tableErrorMsg = new Dictionary<string, string>
        {
            { lang + ErrorCode.True, "{0} must be true" },
            { lang + ErrorCode.False, "{0} must be false" },
            { lang + ErrorCode.Null, "{0} must be null" },
            { lang + ErrorCode.NotNull, "{0} is required" },
            { lang + ErrorCode.NotNullOrEmpty, "{0} is required" },
            { lang + ErrorCode.NotNullOrWhiteSpace, "{0} is required" },

            { lang + ErrorCode.Letters, "{0} must contains only letter" },
            { lang + ErrorCode.Digits, "{0} must contains only digit" },
            { lang + ErrorCode.LettersDigitsUnderscore, "{0} must contains only letter, digit or underscore" },

            { lang + ErrorCode.Contains, "{0} must contain: {1}" },
            { lang + ErrorCode.NotContains, "{0} must not contain: {1}" },

            { lang + ErrorCode.StartsWith, "{0} must starts with: {1}" },
            { lang + ErrorCode.EndsWith, "{0} must ends with: {1}" },
            { lang + ErrorCode.FirstCharIn, "{0} first char must be in: {1}" },
            { lang + ErrorCode.FirstCharNotIn, "{0} first char must be not in: {1}" },
            { lang + ErrorCode.FirstCharLetter, "{0} first char must be a letter" },

            { lang + ErrorCode.BetweenLength, "{0} must be between {1} and {2} characters long" },
            { lang + ErrorCode.MinLength, "{0} must be at least {1} characters long" },
            { lang + ErrorCode.MaxLength, "{0} must be no more than {1} characters long" },
            { lang + ErrorCode.ExactLength, "{0} must be exactly {1} characters long" },

            { lang + ErrorCode.Bool, "{0} must be a boolean" },
            { lang + ErrorCode.Int, "{0} must be an integer" },
            { lang + ErrorCode.Uint, "{0} must be an unsigned integer" },
            { lang + ErrorCode.Number, "{0} must be a number" },
            { lang + ErrorCode.String, "{0} must be a string" },

            { lang + ErrorCode.StrToInt, "{0} must be an integer" },
            { lang + ErrorCode.StrToUint, "{0} must be an unsigned integer" },
            { lang + ErrorCode.StrToNumber, "{0} must be a number" },

            { lang + ErrorCode.EqualsString, "{0} must be equal to: {1}" },
            { lang + ErrorCode.EqualsDate, "{0} must be equal to the specified date: {1}" },

            { lang + ErrorCode.FormatDate, "{0} must be a valid date" },

            { lang + ErrorCode.Email, "{0} must be a valid email address" },

            { lang + ErrorCode.BankIban, "{0} must be a valid IBAN" },
            { lang + ErrorCode.BankCardNumber, "{0} must be a valid Card Number" },
        };

        return tableErrorMsg;
    }

    /// <summary>
    /// en-US means English (United States) — American English.
    /// </summary>
    /// <returns></returns>
    static Dictionary<string, string> Build_en_US()
    {
        string lang = BuildCodeLang("en-US");
        Dictionary<string, string> tableErrorMsg = new Dictionary<string, string>
        {
            { lang + ErrorCode.True, "{0} must be true" },
            { lang + ErrorCode.False, "{0} must be false" },
            { lang + ErrorCode.Null, "{0} must be null" },
            { lang + ErrorCode.NotNull, "{0} is required" },
            { lang + ErrorCode.NotNullOrEmpty, "{0} is required" },
            { lang + ErrorCode.NotNullOrWhiteSpace, "{0} is required" },

            { lang + ErrorCode.Letters, "{0} must contain only letters" },
            { lang + ErrorCode.Digits, "{0} must contain only digits" },
            { lang + ErrorCode.LettersDigitsUnderscore, "{0} must contain only letters, digits, or underscores" },

            { lang + ErrorCode.Contains, "{0} must contain: {1}" },
            { lang + ErrorCode.NotContains, "{0} must not contain: {1}" },

            { lang + ErrorCode.StartsWith, "{0} must start with: {1}" },
            { lang + ErrorCode.EndsWith, "{0} must end with: {1}" },
            { lang + ErrorCode.FirstCharIn, "{0}'s first character must be one of: {1}" },
            { lang + ErrorCode.FirstCharNotIn, "{0}'s first character must not be one of: {1}" },
            { lang + ErrorCode.FirstCharLetter, "{0} first char must be a letter" },

            { lang + ErrorCode.BetweenLength, "{0} must be between {1} and {2} characters long" },
            { lang + ErrorCode.MinLength, "{0} must be at least {1} characters long" },
            { lang + ErrorCode.MaxLength, "{0} must be no more than {1} characters long" },
            { lang + ErrorCode.ExactLength, "{0} must be exactly {1} characters long" },

            { lang + ErrorCode.Bool, "{0} must be a Boolean value" },
            { lang + ErrorCode.Int, "{0} must be an integer" },
            { lang + ErrorCode.Uint, "{0} must be an unsigned integer" },
            { lang + ErrorCode.Number, "{0} must be a number" },
            { lang + ErrorCode.String, "{0} must be a string" },

            { lang + ErrorCode.StrToInt, "{0} must be an integer" },
            { lang + ErrorCode.StrToUint, "{0} must be an unsigned integer" },
            { lang + ErrorCode.StrToNumber, "{0} must be a number" },

            { lang + ErrorCode.EqualsString, "{0} must be equal to: {1}" },
            { lang + ErrorCode.EqualsDate, "{0} must be equal to the specified date: {1}" },
            { lang + ErrorCode.FormatDate, "{0} must be a valid date" },

            { lang + ErrorCode.Email, "{0} must be a valid email address" },
            { lang + ErrorCode.BankIban, "{0} must be a valid IBAN" },
            { lang + ErrorCode.BankCardNumber, "{0} must be a valid card number" },
        };

        return tableErrorMsg;
    }

    /// <summary>
    /// Italian (Italy)
    /// </summary>
    /// <returns></returns>
    static Dictionary<string, string> Build_it_IT()
    {
        string lang = BuildCodeLang("it-IT");
        Dictionary<string, string> tableErrorMsg = new Dictionary<string, string>
        {
            { lang + ErrorCode.True, "{0} deve essere true" },
            { lang + ErrorCode.False, "{0} deve essere false" },
            { lang + ErrorCode.Null, "{0} deve essere null" },
            { lang + ErrorCode.NotNull, "{0} è obbligatorio" },
            { lang + ErrorCode.NotNullOrEmpty, "{0} è obbligatorio" },
            { lang + ErrorCode.NotNullOrWhiteSpace, "{0} è obbligatorio" },

            { lang + ErrorCode.Letters, "{0} deve contenere solo lettere" },
            { lang + ErrorCode.Digits, "{0} deve contenere solo cifre" },
            { lang + ErrorCode.LettersDigitsUnderscore, "{0} deve contenere solo lettere, cifre o il carattere underscore" },

            { lang + ErrorCode.Contains, "{0} deve contenere: {1}" },
            { lang + ErrorCode.NotContains, "{0} non deve contenere: {1}" },

            { lang + ErrorCode.StartsWith, "{0} deve iniziare con: {1}" },
            { lang + ErrorCode.EndsWith, "{0} deve terminare con: {1}" },
            { lang + ErrorCode.FirstCharIn, "{0}: il primo carattere deve essere uno dei seguenti: {1}" },
            { lang + ErrorCode.FirstCharNotIn, "{0}: il primo carattere non deve essere uno dei seguenti: {1}" },
            { lang + ErrorCode.FirstCharLetter, "{0} il primo carattere deve essere una lettera" },

            { lang + ErrorCode.BetweenLength, "{0} deve avere una lunghezza compresa tra {1} e {2} caratteri" },
            { lang + ErrorCode.MinLength, "{0} deve avere almeno {1} caratteri"  },
            { lang + ErrorCode.MaxLength, "{0} non deve avere più di {1} caratteri" },
            { lang + ErrorCode.ExactLength, "{0} deve avere esattamente {1} caratteri"  },

            { lang + ErrorCode.Bool, "{0} deve essere un valore booleano" },
            { lang + ErrorCode.Int, "{0} deve essere un numero intero" },
            { lang + ErrorCode.Uint, "{0} deve essere un numero intero senza segno" },
            { lang + ErrorCode.Number, "{0} deve essere un numero" },
            { lang + ErrorCode.String, "{0} deve essere una stringa" },

            { lang + ErrorCode.StrToInt, "{0} deve essere un numero intero" },
            { lang + ErrorCode.StrToUint, "{0} deve essere un numero intero senza segno" },
            { lang + ErrorCode.StrToNumber, "{0} deve essere un numero" },

            { lang + ErrorCode.EqualsString, "{0} deve essere uguale a: {1}" },
            { lang + ErrorCode.EqualsDate, "{0} deve essere uguale alla data specificata: {1}" },

            { lang + ErrorCode.FormatDate, "{0} deve essere una data valida" },

            { lang + ErrorCode.Email, "{0} deve essere un indirizzo email valido" },

            { lang + ErrorCode.BankIban, "{0} deve essere un IBAN valido" },
            { lang + ErrorCode.BankCardNumber, "{0} deve essere un numero di carta valido" },

        };

        return tableErrorMsg;
    }

    /// <summary>
    /// German (Germany)
    /// </summary>
    /// <returns></returns>
    static Dictionary<string, string> Build_de_DE()
    {
        string lang = BuildCodeLang("de-DE");
        Dictionary<string, string> tableErrorMsg = new Dictionary<string, string>
        {
            { lang + ErrorCode.True, "{0} muss wahr sein" },
            { lang + ErrorCode.False, "{0} muss falsch sein" },
            { lang + ErrorCode.Null, "{0} muss null sein" },
            { lang + ErrorCode.NotNull, "{0} ist erforderlich" },
            { lang + ErrorCode.NotNullOrEmpty, "{0} ist erforderlich" },
            { lang + ErrorCode.NotNullOrWhiteSpace, "{0} ist erforderlich" },

            { lang + ErrorCode.Letters, "{0} darf nur Buchstaben enthalten" },
            { lang + ErrorCode.Digits, "{0} darf nur Ziffern enthalten" },
            { lang + ErrorCode.LettersDigitsUnderscore, "{0} darf nur Buchstaben, Ziffern oder Unterstriche enthalten" },

            { lang + ErrorCode.Contains, "{0} muss Folgendes enthalten: {1}" },
            { lang + ErrorCode.NotContains, "{0} darf Folgendes nicht enthalten: {1}" },

            { lang + ErrorCode.StartsWith, "{0} muss mit folgendem beginnen: {1}" },
            { lang + ErrorCode.EndsWith, "{0} muss mit folgendem enden: {1}" },
            { lang + ErrorCode.FirstCharIn, "{0}: das erste Zeichen muss eines der folgenden sein: {1}" },
            { lang + ErrorCode.FirstCharNotIn, "{0}: das erste Zeichen darf nicht eines der folgenden sein: {1}" },
            { lang + ErrorCode.FirstCharLetter, "{0} das erste Zeichen muss ein Buchstabe sein" },

            { lang + ErrorCode.BetweenLength, "{0} muss zwischen {1} und {2} Zeichen lang sein" },
            { lang + ErrorCode.MinLength, "{0} muss mindestens {1} Zeichen lang sein"  },
            { lang + ErrorCode.MaxLength, "{0} darf höchstens {1} Zeichen lang sein" },
            { lang + ErrorCode.ExactLength, "{0} muss genau {1} Zeichen lang sein"  },

            { lang + ErrorCode.Bool, "{0} muss ein boolescher Wert sein" },
            { lang + ErrorCode.Int, "{0} muss eine ganze Zahl sein" },
            { lang + ErrorCode.Uint, "{0} muss eine vorzeichenlose ganze Zahl sein" },
            { lang + ErrorCode.Number, "{0} muss eine Zahl sein" },
            { lang + ErrorCode.String, "{0} muss eine Zeichenkette sein" },

            { lang + ErrorCode.StrToInt, "{0} muss eine ganze Zahl sein" },
            { lang + ErrorCode.StrToUint, "{0} muss eine vorzeichenlose ganze Zahl sein" },
            { lang + ErrorCode.StrToNumber, "{0} muss eine Zahl sein" },

            { lang + ErrorCode.EqualsString, "{0} muss gleich sein mit: {1}" },
            { lang + ErrorCode.EqualsDate, "{0} muss gleich dem angegebenen Datum sein: {1}" },

            { lang + ErrorCode.FormatDate, "{0} muss ein gültiges Datum sein" },

            { lang + ErrorCode.Email, "{0} muss eine gültige E-Mail-Adresse sein" },

            { lang + ErrorCode.BankIban, "{0} muss eine gültige IBAN sein" },
            { lang + ErrorCode.BankCardNumber, "{0} muss eine gültige Kartennummer sein" },
        };

        return tableErrorMsg;
    }

    /// <summary>
    /// es-ES means Spanish (Spain)
    /// </summary>
    /// <returns></returns>
    static Dictionary<string, string> Build_es_ES()
    {
        string lang = BuildCodeLang("es-ES");
        Dictionary<string, string> tableErrorMsg = new Dictionary<string, string>
        {
            { lang + ErrorCode.True, "{0} debe ser verdadero" },
            { lang + ErrorCode.False, "{0} debe ser falso" },
            { lang + ErrorCode.Null, "{0} debe ser nulo" },
            { lang + ErrorCode.NotNull, "{0} es obligatorio" },
            { lang + ErrorCode.NotNullOrEmpty, "{0} es obligatorio" },
            { lang + ErrorCode.NotNullOrWhiteSpace, "{0} es obligatorio" },

            { lang + ErrorCode.Letters, "{0} debe contener solo letras" },
            { lang + ErrorCode.Digits, "{0} debe contener solo dígitos" },
            { lang + ErrorCode.LettersDigitsUnderscore, "{0} debe contener solo letras, dígitos o el carácter carácter de subrayado (guion bajo)" },

            { lang + ErrorCode.Contains, "{0} debe contener: {1}" },
            { lang + ErrorCode.NotContains, "{0} no debe contener: {1}" },

            { lang + ErrorCode.StartsWith, "{0} debe comenzar por: {1}" },
            { lang + ErrorCode.EndsWith, "{0} debe terminar en: {1}" },
            { lang + ErrorCode.FirstCharIn, "{0} debe tener como primer carácter uno de los siguientes: {1}" },
            { lang + ErrorCode.FirstCharNotIn, "{0} no debe tener como primer carácter uno de los siguientes: {1}" },
            { lang + ErrorCode.FirstCharLetter, "{0} El primer carácter debe ser una letra" },

            { lang + ErrorCode.BetweenLength, "{0} debe tener entre {1} y {2} caracteres" },
            { lang + ErrorCode.MinLength, "{0} debe tener al menos {1} caracteres"  },
            { lang + ErrorCode.MaxLength, "{0} no debe tener más de {1} caracteres" },
            { lang + ErrorCode.ExactLength, "{0} debe tener exactamente {1} caracteres"  },

            { lang + ErrorCode.Bool, "{0} debe ser un valor booleano" },
            { lang + ErrorCode.Int, "{0} debe ser un número entero" },
            { lang + ErrorCode.Uint, "{0} debe ser un número entero sin signo" },
            { lang + ErrorCode.Number, "{0} debe ser un número" },
            { lang + ErrorCode.String, "{0} debe ser una cadena de texto" },

            { lang + ErrorCode.StrToInt, "{0} debe ser un número entero" },
            { lang + ErrorCode.StrToUint, "{0} debe ser un número entero sin signo" },
            { lang + ErrorCode.StrToNumber, "{0} debe ser un número" },

            { lang + ErrorCode.EqualsString, "{0} debe ser igual a: {1}" },
            { lang + ErrorCode.EqualsDate, "{0} debe ser igual a la fecha especificada: {1}" },

            { lang + ErrorCode.FormatDate, "{0} debe ser una fecha válida" },

            { lang + ErrorCode.Email, "{0} debe ser una dirección de correo electrónico válida" },

            { lang + ErrorCode.BankIban, "{0} debe ser un IBAN válido" },
            { lang + ErrorCode.BankCardNumber, "{0} debe ser un número de tarjeta válido" },
        };

        return tableErrorMsg;
    }

    static Dictionary<string, string> Build_fr_FR()
    {
        string lang = BuildCodeLang("fr-FR");
        Dictionary<string, string> tableErrorMsg = new Dictionary<string, string>
        {
            { lang + ErrorCode.True, "{0} doit être vrai" },
            { lang + ErrorCode.False, "{0} doit être faux" },
            { lang + ErrorCode.Null, "{0} doit être null" },
            { lang + ErrorCode.NotNull, "{0} est requis" },
            { lang + ErrorCode.NotNullOrEmpty, "{0} est requis" },
            { lang + ErrorCode.NotNullOrWhiteSpace, "{0} est requis" },
            { lang + ErrorCode.Letters, "{0} doit contenir seulement des lettres" },
            { lang + ErrorCode.Digits, "{0} doit contenir seulement des chiffres" },
            { lang + ErrorCode.LettersDigitsUnderscore, "{0} doit contenir seulement des lettres, chiffres ou le caractère underscore" },

            { lang + ErrorCode.Contains, "{0} doit contenir: {1}" },
            { lang + ErrorCode.NotContains, "{0} ne doit pas contenir: {1}" },

            { lang + ErrorCode.StartsWith, "{0} doit commencer par: {1}" },
            { lang + ErrorCode.EndsWith, "{0} doit se terminer par: {1}" },
            { lang + ErrorCode.FirstCharIn, "{0} doit avoir en premier un de ces caractère(s): {1}" },
            { lang + ErrorCode.FirstCharNotIn, "{0} ne doit pas avoir en premier un de ces caractère(s): {1}" },
            { lang + ErrorCode.FirstCharLetter, "{0} le premier caractère doit être une lettre" },

            { lang + ErrorCode.BetweenLength, "{0} doit contenir entre {1} et {2} caractères" },
            { lang + ErrorCode.MinLength, "{0} doit contenir au moins {1} caractères"  },
            { lang + ErrorCode.MaxLength, "{0} doit contenir au maximum {1} caractères" },
            { lang + ErrorCode.ExactLength, "{0} doit contenir exactement {1} caractères"  },

            { lang + ErrorCode.Bool, "{0} doit être une valeur booléenne" },
            { lang + ErrorCode.Int, "{0} doit être un entier" },
            { lang + ErrorCode.Uint, "{0} doit être un entier non signé" },
            { lang + ErrorCode.Number, "{0} doit être un nombre" },
            { lang + ErrorCode.String, "{0} doit être une chaîne de caractères" },

            { lang + ErrorCode.StrToInt, "{0} doit être un entier" },
            { lang + ErrorCode.StrToUint, "{0} doit être un entier non signé" },
            { lang + ErrorCode.StrToNumber, "{0} doit être un nombre" },

            { lang + ErrorCode.EqualsString, "{0} doit être égal à : {1}" },
            { lang + ErrorCode.EqualsDate, "{0} doit être égal à la date spécifiée : {1}" },

            { lang + ErrorCode.FormatDate, "{0} doit être une date valide" },

            { lang + ErrorCode.Email, "{0} doit être une adresse email valide" },

            { lang + ErrorCode.BankIban, "{0} doit être un IBAN valide" },
            { lang + ErrorCode.BankCardNumber, "{0} doit être un numéro de carte valide" },

        };

        return tableErrorMsg;
    }

    /// <summary>
    /// Chinese (Simplified, China)
    /// </summary>
    /// <returns></returns>
    static Dictionary<string, string> Build_zh_CN()
    {
        string lang = BuildCodeLang("zh-CN");
        Dictionary<string, string> tableErrorMsg = new Dictionary<string, string>
        {
            { lang + ErrorCode.True, "{0} 必须为 true" },
            { lang + ErrorCode.False, "{0} 必须为 false" },
            { lang + ErrorCode.Null, "{0} 必须为 null" },
            { lang + ErrorCode.NotNull, "{0} 为必填项" },
            { lang + ErrorCode.NotNullOrEmpty, "{0} 为必填项" },
            { lang + ErrorCode.NotNullOrWhiteSpace, "{0} 为必填项" },

            { lang + ErrorCode.Letters, "{0} 只能包含字母" },
            { lang + ErrorCode.Digits, "{0} 只能包含数字" },
            { lang + ErrorCode.LettersDigitsUnderscore, "{0} 只能包含字母、数字或下划线" },

            { lang + ErrorCode.Contains, "{0} 必须包含：{1}" },
            { lang + ErrorCode.NotContains, "{0} 不能包含：{1}" },

            { lang + ErrorCode.StartsWith, "{0} 必须以以下内容开头：{1}" },
            { lang + ErrorCode.EndsWith, "{0} 必须以以下内容结尾：{1}" },
            { lang + ErrorCode.FirstCharIn, "{0} 的第一个字符必须是以下字符之一：{1}" },
            { lang + ErrorCode.FirstCharNotIn, "{0} 的第一个字符不能是以下字符之一：{1}" },
            { lang + ErrorCode.FirstCharLetter, "{0} 第一个字符必须是字母" },

            { lang + ErrorCode.BetweenLength, "{0} 的长度必须介于 {1} 和 {2} 个字符之间" },
            { lang + ErrorCode.MinLength, "{0} 的长度至少为 {1} 个字符" },
            { lang + ErrorCode.MaxLength, "{0} 的长度不能超过 {1} 个字符" },
            { lang + ErrorCode.ExactLength, "{0} 的长度必须正好为 {1} 个字符" },

            { lang + ErrorCode.Bool, "{0} 必须是布尔值" },
            { lang + ErrorCode.Int, "{0} 必须是整数" },
            { lang + ErrorCode.Uint, "{0} 必须是无符号整数" },
            { lang + ErrorCode.Number, "{0} 必须是数字" },
            { lang + ErrorCode.String, "{0} 必须是字符串" },

            { lang + ErrorCode.StrToInt, "{0} 必须是整数" },
            { lang + ErrorCode.StrToUint, "{0} 必须是无符号整数" },
            { lang + ErrorCode.StrToNumber, "{0} 必须是数字" },

            { lang + ErrorCode.EqualsString, "{0} 必须等于：{1}" },
            { lang + ErrorCode.EqualsDate, "{0} 必须等于指定日期：{1}" },
            { lang + ErrorCode.FormatDate, "{0} 必须是有效的日期" },

            { lang + ErrorCode.Email, "{0} 必须是有效的电子邮件地址" },
            { lang + ErrorCode.BankIban, "{0} 必须是有效的 IBAN" },
            { lang + ErrorCode.BankCardNumber, "{0} 必须是有效的银行卡号" },
        };

        return tableErrorMsg;
    }

    /// <summary>
    /// Hindi (India)
    /// </summary>
    /// <returns></returns>
    static Dictionary<string, string> Build_hi_IN()
    {
        string lang = BuildCodeLang("hi-IN");
        Dictionary<string, string> tableErrorMsg = new Dictionary<string, string>
        {
            { lang + ErrorCode.True, "{0} सत्य होना चाहिए।" },
            { lang + ErrorCode.False, "{0} झूठा होना चाहिए।" },

            { lang + ErrorCode.Null, "{0} का मान null होना चाहिए" },
            { lang + ErrorCode.NotNull, "{0} आवश्यक है" },
            { lang + ErrorCode.NotNullOrEmpty, "{0} आवश्यक है" },
            { lang + ErrorCode.NotNullOrWhiteSpace, "{0} आवश्यक है" },

            { lang + ErrorCode.Letters, "{0} में केवल अक्षर होने चाहिए" },
            { lang + ErrorCode.Digits, "{0} में केवल अंक होने चाहिए" },
            { lang + ErrorCode.LettersDigitsUnderscore, "{0} में केवल अक्षर, अंक या अंडरस्कोर होना चाहिए" },

            { lang + ErrorCode.Contains, "{0} में यह शामिल होना चाहिए: {1}" },
            { lang + ErrorCode.NotContains, "{0} में यह शामिल नहीं होना चाहिए: {1}" },

            { lang + ErrorCode.StartsWith, "{0} की शुरुआत इनसे होनी चाहिए: {1}" },
            { lang + ErrorCode.EndsWith, "{0} का अंत इनसे होना चाहिए: {1}" },
            { lang + ErrorCode.FirstCharIn, "{0} का पहला अक्षर इनमें से एक होना चाहिए: {1}" },
            { lang + ErrorCode.FirstCharNotIn, "{0} का पहला अक्षर इनमें से कोई नहीं होना चाहिए: {1}" },
            { lang + ErrorCode.FirstCharLetter, "{0} पहला अक्षर एक अक्षर होना चाहिए।" },

            { lang + ErrorCode.BetweenLength, "{0} की लंबाई {1} और {2} अक्षरों के बीच होनी चाहिए" },
            { lang + ErrorCode.MinLength, "{0} की लंबाई कम से कम {1} अक्षर होनी चाहिए" },
            { lang + ErrorCode.MaxLength, "{0} की लंबाई अधिकतम {1} अक्षर होनी चाहिए" },
            { lang + ErrorCode.ExactLength, "{0} की लंबाई ठीक {1} अक्षर होनी चाहिए" },

            { lang + ErrorCode.Bool, "{0} एक बूलियन मान होना चाहिए" },
            { lang + ErrorCode.Int, "{0} एक पूर्णांक होना चाहिए" },
            { lang + ErrorCode.Uint, "{0} एक हस्ताक्षरित पूर्णांक होना चाहिए" },
            { lang + ErrorCode.Number, "{0} एक संख्या होनी चाहिए" },
            { lang + ErrorCode.String, "{0} एक स्ट्रिंग होनी चाहिए" },

            { lang + ErrorCode.StrToInt, "{0} एक पूर्णांक होना चाहिए" },
            { lang + ErrorCode.StrToUint, "{0} एक हस्ताक्षरित पूर्णांक होना चाहिए" },
            { lang + ErrorCode.StrToNumber, "{0} एक संख्या होनी चाहिए" },

            { lang + ErrorCode.EqualsString, "{0} इसके बराबर होना चाहिए: {1}" },
            { lang + ErrorCode.EqualsDate, "{0} निर्दिष्ट दिनांक के बराबर होना चाहिए: {1}" },
            { lang + ErrorCode.FormatDate, "{0} एक मान्य दिनांक होनी चाहिए" },

            { lang + ErrorCode.Email, "{0} एक मान्य ई-मेल पता होना चाहिए" },
            { lang + ErrorCode.BankIban, "{0} एक मान्य IBAN होना चाहिए" },
            { lang + ErrorCode.BankCardNumber, "{0} एक मान्य कार्ड नंबर होना चाहिए" },
        };

        return tableErrorMsg;
    }

    /// <summary>
    /// Portuguese (Portugal)
    /// </summary>
    /// <returns></returns>
    static Dictionary<string, string> Build_pt_PT()
    {
        string lang = BuildCodeLang("pt-PT");
        Dictionary<string, string> tableErrorMsg = new Dictionary<string, string>
        {
            { lang + ErrorCode.True, "{0} deve ser verdadeiro" },
            { lang + ErrorCode.False, "{0} deve ser falso" },
            { lang + ErrorCode.Null, "{0} deve ser nulo" },
            { lang + ErrorCode.NotNull, "{0} é obrigatório" },
            { lang + ErrorCode.NotNullOrEmpty, "{0} é obrigatório" },
            { lang + ErrorCode.NotNullOrWhiteSpace, "{0} é obrigatório" },

            { lang + ErrorCode.Letters, "{0} deve conter apenas letras" },
            { lang + ErrorCode.Digits, "{0} deve conter apenas algarismos" },
            { lang + ErrorCode.LettersDigitsUnderscore, "{0} deve conter apenas letras, algarismos ou o carácter de sublinhado" },

            { lang + ErrorCode.Contains, "{0} deve conter: {1}" },
            { lang + ErrorCode.NotContains, "{0} não deve conter: {1}" },

            { lang + ErrorCode.StartsWith, "{0} deve começar por: {1}" },
            { lang + ErrorCode.EndsWith, "{0} deve terminar por: {1}" },
            { lang + ErrorCode.FirstCharIn, "{0} deve ter como primeiro carácter um dos seguintes: {1}" },
            { lang + ErrorCode.FirstCharNotIn, "{0} não deve ter como primeiro carácter um dos seguintes: {1}" },
            { lang + ErrorCode.FirstCharLetter, "{0} O primeiro caractere deve ser uma letra" },

            { lang + ErrorCode.BetweenLength, "{0} deve ter entre {1} e {2} caracteres" },
            { lang + ErrorCode.MinLength, "{0} deve ter pelo menos {1} caracteres" },
            { lang + ErrorCode.MaxLength, "{0} não deve ter mais de {1} caracteres" },
            { lang + ErrorCode.ExactLength, "{0} deve ter exactamente {1} caracteres" },

            { lang + ErrorCode.Bool, "{0} deve ser um valor booleano" },
            { lang + ErrorCode.Int, "{0} deve ser um número inteiro" },
            { lang + ErrorCode.Uint, "{0} deve ser um número inteiro sem sinal" },
            { lang + ErrorCode.Number, "{0} deve ser um número" },
            { lang + ErrorCode.String, "{0} deve ser uma cadeia de caracteres" },

            { lang + ErrorCode.StrToInt, "{0} deve ser um número inteiro" },
            { lang + ErrorCode.StrToUint, "{0} deve ser um número inteiro sem sinal" },
            { lang + ErrorCode.StrToNumber, "{0} deve ser um número" },

            { lang + ErrorCode.EqualsString, "{0} deve ser igual a: {1}" },
            { lang + ErrorCode.EqualsDate, "{0} deve ser igual à data especificada: {1}" },
            { lang + ErrorCode.FormatDate, "{0} deve ser uma data válida" },

            { lang + ErrorCode.Email, "{0} deve ser um endereço de e-mail válido" },
            { lang + ErrorCode.BankIban, "{0} deve ser um IBAN válido" },
            { lang + ErrorCode.BankCardNumber, "{0} deve ser um número de cartão válido" },
        };

        return tableErrorMsg;
    }

    /// <summary>
    /// Portuguese (Brazil)
    /// </summary>
    /// <returns></returns>
    static Dictionary<string, string> Build_pt_BR()
    {
        string lang = BuildCodeLang("pt-BR");
        Dictionary<string, string> tableErrorMsg = new Dictionary<string, string>
        {
            { lang + ErrorCode.True, "{0} deve ser verdadeiro" },
            { lang + ErrorCode.False, "{0} deve ser falso" },
            { lang + ErrorCode.Null, "{0} deve ser nulo" },
            { lang + ErrorCode.NotNull, "{0} é obrigatório" },
            { lang + ErrorCode.NotNullOrEmpty, "{0} é obrigatório" },
            { lang + ErrorCode.NotNullOrWhiteSpace, "{0} é obrigatório" },

            { lang + ErrorCode.Letters, "{0} deve conter apenas letras" },
            { lang + ErrorCode.Digits, "{0} deve conter apenas dígitos" },
            { lang + ErrorCode.LettersDigitsUnderscore, "{0} deve conter apenas letras, dígitos ou sublinhado" },

            { lang + ErrorCode.Contains, "{0} deve conter: {1}" },
            { lang + ErrorCode.NotContains, "{0} não deve conter: {1}" },

            { lang + ErrorCode.StartsWith, "{0} deve começar com: {1}" },
            { lang + ErrorCode.EndsWith, "{0} deve terminar com: {1}" },
            { lang + ErrorCode.FirstCharIn, "{0} deve ter como primeiro caractere um dos seguintes: {1}" },
            { lang + ErrorCode.FirstCharNotIn, "{0} não deve ter como primeiro caractere um dos seguintes: {1}" },
            { lang + ErrorCode.FirstCharLetter, "{0} O primeiro caractere deve ser uma letra" },

            { lang + ErrorCode.BetweenLength, "{0} deve ter entre {1} e {2} caracteres" },
            { lang + ErrorCode.MinLength, "{0} deve ter pelo menos {1} caracteres" },
            { lang + ErrorCode.MaxLength, "{0} não deve ter mais de {1} caracteres" },
            { lang + ErrorCode.ExactLength, "{0} deve ter exatamente {1} caracteres" },

            { lang + ErrorCode.Bool, "{0} deve ser um valor booleano" },
            { lang + ErrorCode.Int, "{0} deve ser um número inteiro" },
            { lang + ErrorCode.Uint, "{0} deve ser um número inteiro sem sinal" },
            { lang + ErrorCode.Number, "{0} deve ser um número" },
            { lang + ErrorCode.String, "{0} deve ser uma string" },

            { lang + ErrorCode.StrToInt, "{0} deve ser um número inteiro" },
            { lang + ErrorCode.StrToUint, "{0} deve ser um número inteiro sem sinal" },
            { lang + ErrorCode.StrToNumber, "{0} deve ser um número" },

            { lang + ErrorCode.EqualsString, "{0} deve ser igual a: {1}" },
            { lang + ErrorCode.EqualsDate, "{0} deve ser igual à data especificada: {1}" },
            { lang + ErrorCode.FormatDate, "{0} deve ser uma data válida" },

            { lang + ErrorCode.Email, "{0} deve ser um endereço de e-mail válido" },
            { lang + ErrorCode.BankIban, "{0} deve ser um IBAN válido" },
            { lang + ErrorCode.BankCardNumber, "{0} deve ser um número de cartão válido" },
        };

        return tableErrorMsg;
    }

    /// <summary>
    /// Danish (Denmark)
    /// </summary>
    /// <returns></returns>
    static Dictionary<string, string> Build_da_DK()
    {
        string lang = BuildCodeLang("da-DK");
        Dictionary<string, string> tableErrorMsg = new Dictionary<string, string>
        {
            { lang + ErrorCode.True, "{0} skal være sand" },
            { lang + ErrorCode.False, "{0} skal være falsk" },
            { lang + ErrorCode.Null, "{0} skal være null" },
            { lang + ErrorCode.NotNull, "{0} er påkrævet" },
            { lang + ErrorCode.NotNullOrEmpty, "{0} er påkrævet" },
            { lang + ErrorCode.NotNullOrWhiteSpace, "{0} er påkrævet" },

            { lang + ErrorCode.Letters, "{0} må kun indeholde bogstaver" },
            { lang + ErrorCode.Digits, "{0} må kun indeholde cifre" },
            { lang + ErrorCode.LettersDigitsUnderscore, "{0} må kun indeholde bogstaver, cifre eller understreg" },

            { lang + ErrorCode.Contains, "{0} skal indeholde: {1}" },
            { lang + ErrorCode.NotContains, "{0} må ikke indeholde: {1}" },

            { lang + ErrorCode.StartsWith, "{0} skal starte med: {1}" },
            { lang + ErrorCode.EndsWith, "{0} skal slutte med: {1}" },
            { lang + ErrorCode.FirstCharIn, "{0} skal have som første tegn et af følgende: {1}" },
            { lang + ErrorCode.FirstCharNotIn, "{0} må ikke have som første tegn et af følgende: {1}" },
            { lang + ErrorCode.FirstCharLetter, "{0} Det første tegn skal være et bogstav" },

            { lang + ErrorCode.BetweenLength, "{0} skal have mellem {1} og {2} tegn" },
            { lang + ErrorCode.MinLength, "{0} skal have mindst {1} tegn" },
            { lang + ErrorCode.MaxLength, "{0} må ikke have mere end {1} tegn" },
            { lang + ErrorCode.ExactLength, "{0} skal have præcis {1} tegn" },

            { lang + ErrorCode.Bool, "{0} skal være en boolesk værdi" },
            { lang + ErrorCode.Int, "{0} skal være et heltal" },
            { lang + ErrorCode.Uint, "{0} skal være et usigneret heltal" },
            { lang + ErrorCode.Number, "{0} skal være et tal" },
            { lang + ErrorCode.String, "{0} skal være en tekststreng" },

            { lang + ErrorCode.StrToInt, "{0} skal være et heltal" },
            { lang + ErrorCode.StrToUint, "{0} skal være et usigneret heltal" },
            { lang + ErrorCode.StrToNumber, "{0} skal være et tal" },

            { lang + ErrorCode.EqualsString, "{0} skal være lig med: {1}" },
            { lang + ErrorCode.EqualsDate, "{0} skal være lig med den angivne dato: {1}" },

            { lang + ErrorCode.FormatDate, "{0} skal være en gyldig dato" },

            { lang + ErrorCode.Email, "{0} skal være en gyldig e-mailadresse" },

            { lang + ErrorCode.BankIban, "{0} skal være en gyldig IBAN" },
            { lang + ErrorCode.BankCardNumber, "{0} skal være et gyldigt kortnummer" },
        };

        return tableErrorMsg;
    }

    /// <summary>
    /// bengali (Bangladesh)
    /// </summary>
    /// <returns></returns>
    static Dictionary<string, string> Build_bn_BD()
    {
        string lang = BuildCodeLang("bn-BD");
        Dictionary<string, string> tableErrorMsg = new Dictionary<string, string>
        {
            { lang + ErrorCode.True, "{0} সত্য হতে হবে" },
            { lang + ErrorCode.False, "{0} মিথ্যা হতে হবে" },
            { lang + ErrorCode.Null, "{0} শূন্য হতে হবে" },
            { lang + ErrorCode.NotNull, "{0} প্রয়োজনীয়" },
            { lang + ErrorCode.NotNullOrEmpty, "{0} প্রয়োজনীয়" },
            { lang + ErrorCode.NotNullOrWhiteSpace, "{0} প্রয়োজনীয়" },

            { lang + ErrorCode.Letters, "{0} শুধুমাত্র অক্ষর রয়েছে থাকতে হবে" },
            { lang + ErrorCode.Digits, "{0} শুধুমাত্র সংখ্যা থাকতে হবে" },
            { lang + ErrorCode.LettersDigitsUnderscore, "{0} শুধুমাত্র অক্ষর, সংখ্যা বা আন্ডারস্কোর থাকতে হবে" },

            { lang + ErrorCode.Contains, "{0} এ থাকতে হবে: {1}" },
            { lang + ErrorCode.NotContains, "{0} এ থাকা উচিত নয়: {1}" },

            { lang + ErrorCode.StartsWith, "{0} এর সাথে শুরু হতে হবে: {1}" },
            { lang + ErrorCode.EndsWith, "{0} এর সাথে শেষ হতে হবে: {1}" },
            { lang + ErrorCode.FirstCharIn, "{0} এর প্রথম অক্ষর এই একটি হতে হবে: {1}" },
            { lang + ErrorCode.FirstCharNotIn, "{0} এর প্রথম অক্ষর এই একটি নয় হতে হবে: {1}" },
            { lang + ErrorCode.FirstCharLetter, "{0} প্রথম অক্ষরটি অবশ্যই একটি বর্ণ হতে হবে।" },

            { lang + ErrorCode.BetweenLength, "{0} এর দৈর্ঘ্য {1} এবং {2} অক্ষরের মধ্যে হতে হবে" },
            { lang + ErrorCode.MinLength, "{0} এর দৈর্ঘ্য কমপক্ষে {1} অক্ষর হতে হবে" },
            { lang + ErrorCode.MaxLength, "{0} এর দৈর্ঘ্য {1} অক্ষরের বেশি হতে পারে না" },
            { lang + ErrorCode.ExactLength, "{0} এর দৈর্ঘ্য ঠিক {1} অক্ষর হতে হবে" },

            { lang + ErrorCode.Bool, "{0} একটি বুলিয়ান হতে হবে" },
            { lang + ErrorCode.Int, "{0} একটি পূর্ণসংখ্যা হতে হবে" },
            { lang + ErrorCode.Uint, "{0} একটি স্বাক্ষরিত পূর্ণসংখ্যা হতে হবে" },
            { lang + ErrorCode.Number, "{0} একটি সংখ্যা হতে হবে" },
            { lang + ErrorCode.String, "{0} একটি স্ট্রিং হতে হবে" },

            { lang + ErrorCode.StrToInt, "{0} একটি পূর্ণসংখ্যা হতে হবে" },
            { lang + ErrorCode.StrToUint, "{0} একটি স্বাক্ষরিত পূর্ণসংখ্যা হতে হবে" },
            { lang + ErrorCode.StrToNumber, "{0} একটি সংখ্যা হতে হবে" },

            { lang + ErrorCode.EqualsString, "{0} এর সমান হতে হবে: {1}" },
            { lang + ErrorCode.EqualsDate, "{0} নির্দিষ্ট তারিখের সমান হতে হবে: {1}" },
            { lang + ErrorCode.FormatDate, "{0} একটি বৈধ তারিখ হতে হবে" },

            { lang + ErrorCode.Email, "{0} একটি বৈধ ইমেল ঠিকানা হতে হবে" },
            { lang + ErrorCode.BankIban, "{0} একটি বৈধ IBAN হতে হবে" },
            { lang + ErrorCode.BankCardNumber, "{0} একটি বৈধ কার্ড নম্বর হতে হবে" },
        };

        return tableErrorMsg;
    }

    /// <summary>
    /// nl means Dutch — the Dutch language. It is not tied to a specific country.
    /// For the Netherlands, the regional code is nl-NL.
    /// het Nederlands (nl)
    /// • nl : Le néerlandais en général (sans distinction de pays).
    /// • nl-NL : Le néerlandais des Pays-Bas(souvent appelé « hollandais »).
    /// • nl-BE : Le néerlandais de Belgique(le flamand).
    /// </summary>
    /// <returns></returns>
    static Dictionary<string, string> Build_nl()
    {
        string lang = BuildCodeLang("nl");
        Dictionary<string, string> tableErrorMsg = new Dictionary<string, string>
        {
            { lang + ErrorCode.True, "{0} moet waar zijn" },
            { lang + ErrorCode.False, "{0} moet onwaar zijn" },
            { lang + ErrorCode.Null, "{0} moet nul zijn" },
            { lang + ErrorCode.NotNull, "{0} is verplicht" },
            { lang + ErrorCode.NotNullOrEmpty, "{0} is verplicht" },
            { lang + ErrorCode.NotNullOrWhiteSpace, "{0} is verplicht" },

            { lang + ErrorCode.Letters, "{0} moet alleen letters bevatten" },
            { lang + ErrorCode.Digits, "{0} moet alleen cijfers bevatten" },
            { lang + ErrorCode.LettersDigitsUnderscore, "{0} mag alleen letters, cijfers of onderstrepingsteken bevatten" },

            { lang + ErrorCode.Contains, "{0} moet bevatten: {1}" },
            { lang + ErrorCode.NotContains, "{0} mag niet bevatten: {1}" },

            { lang + ErrorCode.StartsWith, "{0} moet beginnen met: {1}" },
            { lang + ErrorCode.EndsWith, "{0} moet eindigen met: {1}" },
            { lang + ErrorCode.FirstCharIn, "{0} eerste teken moet een van deze zijn: {1}" },
            { lang + ErrorCode.FirstCharNotIn, "{0} eerste teken mag niet een van deze zijn: {1}" },
            { lang + ErrorCode.FirstCharLetter, "{0} Het eerste teken moet een letter zijn" },

            { lang + ErrorCode.BetweenLength, "{0} lengte moet tussen {1} en {2} tekens zijn" },
            { lang + ErrorCode.MinLength, "{0} moet minimaal {1} tekens lang zijn" },
            { lang + ErrorCode.MaxLength, "{0} mag niet langer zijn dan {1} tekens" },
            { lang + ErrorCode.ExactLength, "{0} moet exact {1} tekens lang zijn" },

            { lang + ErrorCode.Bool, "{0} moet een booleaan zijn" },
            { lang + ErrorCode.Int, "{0} moet een geheel getal zijn" },
            { lang + ErrorCode.Uint, "{0} moet een geheel getal zonder teken zijn" },
            { lang + ErrorCode.Number, "{0} moet een getal zijn" },
            { lang + ErrorCode.String, "{0} moet een tekenreeks zijn" },

            { lang + ErrorCode.StrToInt, "{0} moet een geheel getal zijn" },
            { lang + ErrorCode.StrToUint, "{0} moet een geheel getal zonder teken zijn" },
            { lang + ErrorCode.StrToNumber, "{0} moet een getal zijn" },

            { lang + ErrorCode.EqualsString, "{0} moet gelijk zijn aan: {1}" },
            { lang + ErrorCode.EqualsDate, "{0} moet gelijk zijn aan de opgegeven datum: {1}" },
            { lang + ErrorCode.FormatDate, "{0} moet een geldige datum zijn" },

            { lang + ErrorCode.Email, "{0} moet een geldig e-mailadres zijn" },
            { lang + ErrorCode.BankIban, "{0} moet een geldige IBAN zijn" },
            { lang + ErrorCode.BankCardNumber, "{0} moet een geldig kaartnummer zijn" },
        };

        return tableErrorMsg;
    }

    static string BuildCodeLang(string codeLang)
    {
        return codeLang.ToLower() + ".";
    }

}
