**

# StockLedger - wymagania funkcjonalne



### Grupa 5 NST: Miłosz Sadowski 170588, Mateusz Rudnicki 170621




### Opis aplikacji



StockLedger to aplikacja służąca do obsługi pojedynczego magazynu. Jest przeznaczona do użytku przez magazyniera i kierownika magazynu. Stanu towaru nie da się w niej poprawić ręcznie. Każda zmiana, np. przyjęcie, wydanie, korekta albo przesunięcie, musi mieć swój dokument. Aktualny stan magazynu, jego wartość i raporty program wylicza z historii tych dokumentów. Towar jest przechowywany w partiach, z których każda ma datę przyjęcia, koszt, lokalizację i opcjonalny termin ważności. Dzięki tym informacjom wiadomo, ile czego leży na magazynie, z którego miejsca należy to wydać, oraz po jakiej cenie zostało zakupione.



### Wymagania funkcjonalne



1. Katalog towarów z następującymi polami: SKU, nazwa, jednostka, cena, waga, kategoria, minimalny stan, termin ważności i metoda wyceny.

2. Wyszukiwanie towaru po nazwie lub SKU oraz filtrowanie po kategorii.

3. Towaru, który ma już historię ruchów, nie można usunąć, można go tylko wycofać.

4. Struktura magazynu w następującym układzie: magazyn -> strefa -> lokalizacja (każda lokalizacja ma określony udźwig w kg).

5. Sprawdzanie udźwigu danej lokalizacji przy przyjęciu oraz przesunięciu towaru.

6. Podgląd procentowej zajętości lokalizacji.

7. Lista kontrahentów (dostawców i odbiorców) ze sprawdzaniem poprawności NIP.

8. Tworzenie dokumentów PZ, WZ i MM

9. Obsługa statusu dokumentów: roboczy, zaksięgowany i anulowany.

10. Automatyczne numerowanie dokumentów w formacie TYP/ROK/NNNN.

11. Każdy dokument księguje się w całości albo wcale. Jeżeli jedna linia się nie powiedzie, to żadna nie zostanie zapisana.

12. Zapis każdej partii z datą przyjęcia, terminem ważności i jej kosztem.

13. Wydawanie towaru według metody FIFO, a dla towarów z terminem ważności według metody FEFO.

14. Wydanie partii, której termin ważności minął, jest nie możliwe.

15. Generowanie listy kompletacyjnej, gdy jedno wydanie obejmuje kilka partii.

16. Wycena zapasów za pomocą FIFO lub średnią ważoną, osobno dla każdego towaru.

17. Ostrzeżenia, gdy stan towaru spada poniżej minimum lub, gdy partia zbliża się do końca terminu ważności.

18. Kartoteka towaru, czyli lista wszystkich ruchów z saldem po każdym z nich.

19. Raporty stanu i wartości magazynu oraz obrotów w wybranym okresie.

20. Inwentaryzacja pojedynczej lokalizacji lub całego magazynu. Różnice między stanem w systemie a spisem tworzą automatycznie dokument PW lub RW.

21. Zapis i odczyt danych z pliku JSON.

22. Obsługa błędów z czytelnymi komunikatami dla użytkownika.


**