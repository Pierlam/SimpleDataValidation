## 0.6.0 Release (2027-XX-XX)

-bug fixing: 
	Netherland translation was not reacheable.
	Some translations were missing.
	
-New validation available:
StrToInt                   Check that the string value is an integer.
StrToUInt                  Check that the string value is an unsigned integer.
StrToNumber                Check that the string value is a number (int, uint, double). Accept comma and dot for decimal separator.

-New chain validation available:

-Improvements:

-Languages:
Added new language for error messages:   


-93 unit tests.

## 0.5.0 Release (2026-12-12)

-New validation available:
FirstCharLetter	           Check that the first char of the string is a letter, upper or lower.
Uint                       Check that the object value is an unsigned integer.

-New chain validation available:
AddFirstCharLetter

-Improvements:
	ValidateMinOne()       If one rule at least is ok, no error, return an empty message.
	
-Languages:
Added new language for error messages:   
Bengali

-90 unit tests.


## 0.4.0 Release (2026-11-11)

-New validation available:
True                       Check that the bool value is true.
False                      Check that the bool value is false.

-New chain validation available:
AddTrue, AddFalse

-Improvements:
	-library now targets both net8.0 and net10.0
	-Possible to create VInst instance in place of using V static class.
    -Added Dankort, HiperCard and RuPay banks.
	
-Languages:
Added new language for error messages:  English-American, Danish. 


-78 unit tests.

## 0.3.0 Release (2026-11-03)

-New validation available:
Null                       Check that the object value is null.
Bool                       Check that the object value is a boolean.
StartsWithCaseInsensitive  Check that the string starts with the provided string, case insensitive.
EndsWith                   Check that the string ends with the provided string, case sensitive. 
EndsWithCaseInsensitive    Check that the string ends with the provided string, case insensitive.
Contains                   Check that the string contains the provided string, case sensitive. 
ContainsCaseInsensitive    Check that the string contains the provided string, case insensitive. 
NotContains                Check that the string does not contain the provided string, case sensitive.
NotContainsCaseInsensitive Check that the string does not contain the provided string, case insensitive.
FormatDate                 Check that the string match the provided (one or more) date format.

-New chain validation available:
AddNull
AddBetweenLength
AddExactLength
AddStartsWithCaseInsensitive
AddEndsWith
AddEndsWithCaseInsensitive
AddContains                    
AddContainsCaseInsensitive     
AddNotContains                
AddNotContainsCaseInsensitive 

-Rework:
CardNumber     Function renamed by BankCardNumber.
AddCardNumber  Function renamed by AddBankCardNumber.
Iban           Function renamed by BankIban. 


-Improvements:
BankCardNumber Now possible to check with all banks. 
.Validate(ValidOptions.StopOnFirstError)    Will stop on the first error.

SetMessageSeparator     Modify the separatorbetween messages, used in chain validation.

-Languages:
Added new language for error messages: Spanish, German, Italian, Portugese, Brazilian, hindi and chinese.  


-63 unit tests, all are green.


## 0.2.0 Release (2026-10-17)

-New validation available:
Text				     Check that the string contains a text, same as NotNullOrWhiteSpace.
Letters  				 Check that the string contains only letter.
Digits  				 Check that the string contains only digit.
LettersDigitsUnderscore  Check that the string contains only letter, digit or underscore.
StartsWith				 Check that the string starts with the provided string.
FirstCharIn				 Check that the first char of the string is one of provided chars.
FirstCharNotIn			 Check that the first char of the string is not one of provided chars.
Number					 Check that the object value is a number: integer, double float or BigInteger.
String 					 Check that the object value is a string.
CardNumber				 Check that the string is a valid card number.

-New chain validation available:
AddNotNullOrEmpty
AddNotNullOrWhiteSpace
AddText
AddStartsWith
AddFirstCharIn
AddFirstCharNotIn
AddCardNumber

-Other functions:
V.Error(errMsg)			return true if the errMsg contains a text.
V.Ok(errMsg)			return true if the errMsg is empty, it's not an error.

-40 unit tests, all are green.

## 0.1.0 Release (2026-10-10)

First version of the library.
Default language for error message is English.
Each message has no end char.

-List of available direct validation methods:
NotNull              Check that the object value is not null.
NotNullOrEmpty       Check that the string value is not empty.
NotNullOrWhiteSpace Check that the string value is not whitespace.
MinLength            Check that the string value has a minimum length.
MaxLength            Check that the string value has a maximum length.
ExactLength         Check that the string value has an exact length.
Email                Check that the string value is a valid email address.
Int                  Check that the object value is an integer.
Iban                 Check that the string value is a valid IBAN number.

-List of available chained validation methods:
AddNotNull  
AddMinLength
AddMaxLength

-Set the language for error messages to French
V.SetLanguage("fr-fr")

You can add a dot to each error message:
V.SetEndMessageDot()

-13 unit tests, all are green.


