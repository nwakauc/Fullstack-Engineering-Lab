"""Simple type/boxing style experiment."""


def show_boxing_equivalent() -> None:
    value = 42
    boxed = value  # Python keeps everything as objects but we can still note the comparison.
    print(f"Value: {value}, Boxed equivalent: {boxed}")
