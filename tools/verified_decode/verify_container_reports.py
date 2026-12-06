"""Compatibility entry point for the retail container LZ decoder."""

import importlib.util
from functools import cache
from pathlib import Path


@cache
def _load_decoder():
    path = Path(__file__).resolve().parents[3] / "azure-dreams-decomp/tools/decoded/lz.py"
    if not path.is_file():
        raise FileNotFoundError(f"Retail LZ decoder requires the sibling decomp checkout: {path}")
    spec = importlib.util.spec_from_file_location("_azure_dreams_decomp_lz", path)
    module = importlib.util.module_from_spec(spec)
    spec.loader.exec_module(module)
    return module.decode


def decode_lz(data, limit=0x200000):
    """Return decoded bytes and the input length through the terminator.

    Callers with a known output bound can supply it; the default bounds a single
    stream to the size of retail PlayStation main RAM.
    """
    return _load_decoder()(data, limit)
