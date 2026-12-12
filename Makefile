.PHONY: test run install

install:
	pip install -e .

test:
	PYTHONPATH=src python -m unittest discover -s tests -v

run:
	python -m injector_fortnite --list
# pk3f-e003
# 76tuyc
