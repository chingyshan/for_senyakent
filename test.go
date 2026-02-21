package main

import (
	"fmt"
	"strings"
)

// Константы
const (
	Pi            = 3.14159
	AppName       = "MetricAnalyzer"
	MaxIterations = 1000
)

// Структура данных
type Person struct {
	Name   string
	Age    int
	Salary float64
	Active bool
}

// Интерфейс
type Calculator interface {
	Add(a, b float64) float64
	Subtract(a, b float64) float64
	Multiply(a, b float64) float64
	Divide(a, b float64) (float64, error)
}

// Реализация калькулятора
type BasicCalculator struct {
	operations int
}

func (c *BasicCalculator) Add(a, b float64) float64 {
	c.operations++
	return a + b
}

func (c *BasicCalculator) Subtract(a, b float64) float64 {
	c.operations++
	return a - b
}

func (c *BasicCalculator) Multiply(a, b float64) float64 {
	c.operations++
	return a * b
}

func (c *BasicCalculator) Divide(a, b float64) (float64, error) {
	c.operations++
	if b == 0 {
		return 0, fmt.Errorf("division by zero")
	}
	return a / b, nil
}

// Функция для демонстрации различных операторов
func demonstrateOperators() {
	// Арифметические операторы
	x := 10
	y := 3
	sum := x + y
	diff := x - y
	product := x * y
	quotient := x / y
	remainder := x % y

	fmt.Printf("x=%d, y=%d\n", x, y)
	fmt.Printf("sum=%d, diff=%d, product=%d, quotient=%d, remainder=%d\n",
		sum, diff, product, quotient, remainder)

	// Операторы сравнения
	if x == y {
		fmt.Println("x equals y")
	} else if x != y {
		if x > y {
			fmt.Println("x > y")
		} else {
			fmt.Println("x < y")
		}
	}

	// Логические операторы
	a := true
	b := false
	fmt.Printf("a && b = %v\n", a && b)
	fmt.Printf("a || b = %v\n", a || b)
	fmt.Printf("!a = %v\n", !a)

	// Битовые операторы
	m := 12                           // 1100 в двоичной
	n := 10                           // 1010 в двоичной
	fmt.Printf("m & n = %d\n", m&n)   // 1000 = 8
	fmt.Printf("m | n = %d\n", m|n)   // 1110 = 14
	fmt.Printf("m ^ n = %d\n", m^n)   // 0110 = 6
	fmt.Printf("m << 2 = %d\n", m<<2) // 110000 = 48
	fmt.Printf("m >> 2 = %d\n", m>>2) // 11 = 3
}

// Функция с циклом for (в разных формах)
func loopDemonstration() {
	// Классический for
	fmt.Println("Classic for loop:")
	for i := 0; i < 5; i++ {
		if i == 2 {
			continue
		}
		if i == 4 {
			break
		}
		fmt.Printf("i = %d\n", i)
	}

	// While-подобный for
	fmt.Println("\nWhile-like for loop:")
	j := 0
	for j < 3 {
		fmt.Printf("j = %d\n", j)
		j++
	}

	// Бесконечный цикл с break
	fmt.Println("\nInfinite loop with break:")
	k := 0
	for {
		if k >= 2 {
			break
		}
		fmt.Printf("k = %d\n", k)
		k++
	}

	// Range loop для срезов
	fmt.Println("\nRange loop over slice:")
	numbers := []int{10, 20, 30, 40, 50}
	for index, value := range numbers {
		fmt.Printf("numbers[%d] = %d\n", index, value)
	}

	// Range loop для map
	fmt.Println("\nRange loop over map:")
	person := map[string]int{
		"Alice": 30,
		"Bob":   25,
		"Carol": 35,
	}
	for name, age := range person {
		fmt.Printf("%s is %d years old\n", name, age)
	}
}

// Функция с defer
func deferDemonstration() {
	defer fmt.Println("This is deferred")
	defer fmt.Println("This is also deferred")

	fmt.Println("Normal execution")
	panic("Something went wrong!") // Демонстрация panic
}

// Функция с обработкой ошибок
func errorHandling() {
	defer func() {
		if r := recover(); r != nil {
			fmt.Printf("Recovered from panic: %v\n", r)
		}
	}()

	deferDemonstration()
}

// Функция с работой со строками
func stringOperations() {
	str := "Hello, World!"

	// Длина строки
	fmt.Printf("Length of '%s': %d\n", str, len(str))

	// Конкатенация
	str2 := str + " How are you?"
	fmt.Println(str2)

	// Разделение строки
	parts := strings.Split(str, ", ")
	fmt.Printf("Split: %v\n", parts)

	// Проверка вхождения
	contains := strings.Contains(str, "World")
	fmt.Printf("Contains 'World': %v\n", contains)
}

// Функция с использованием switch
func switchDemonstration(x int) {
	switch {
	case x < 0:
		fmt.Println("Negative")
	case x == 0:
		fmt.Println("Zero")
	case x > 0 && x < 10:
		fmt.Println("Small positive")
	case x >= 10 && x < 100:
		fmt.Println("Medium positive")
	default:
		fmt.Println("Large positive")
	}

	// Switch с множественными условиями
	day := "Monday"
	switch day {
	case "Saturday", "Sunday":
		fmt.Println("Weekend")
	default:
		fmt.Println("Weekday")
	}
}

// Функция с указателями
func pointerOperations() {
	value := 42
	ptr := &value

	fmt.Printf("Value: %d\n", value)
	fmt.Printf("Pointer: %p\n", ptr)
	fmt.Printf("Dereferenced: %d\n", *ptr)

	*ptr = 100
	fmt.Printf("Modified value: %d\n", value)
}

// Основная функция
func main() {
	fmt.Println("=== Operator Demonstration ===")
	demonstrateOperators()

	fmt.Println("\n=== Loop Demonstration ===")
	loopDemonstration()

	fmt.Println("\n=== Switch Demonstration ===")
	switchDemonstration(-5)
	switchDemonstration(0)
	switchDemonstration(7)
	switchDemonstration(50)
	switchDemonstration(500)

	fmt.Println("\n=== String Operations ===")
	stringOperations()

	fmt.Println("\n=== Pointer Operations ===")
	pointerOperations()

	fmt.Println("\n=== Error Handling with Defer and Recover ===")
	errorHandling()

	// Работа со структурой
	person := Person{
		Name:   "John Doe",
		Age:    30,
		Salary: 50000.0,
		Active: true,
	}

	fmt.Printf("\nPerson: %+v\n", person)

	// Работа с калькулятором
	calc := &BasicCalculator{}
	result1 := calc.Add(10.5, 20.3)
	result2, err := calc.Divide(15.0, 3.0)

	if err != nil {
		fmt.Printf("Error: %v\n", err)
	} else {
		fmt.Printf("10.5 + 20.3 = %.2f\n", result1)
		fmt.Printf("15.0 / 3.0 = %.2f\n", result2)
		fmt.Printf("Total operations: %d\n", calc.operations)
	}
}
